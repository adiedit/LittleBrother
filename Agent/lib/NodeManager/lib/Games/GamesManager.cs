// ════════════════════════════════════════════════════════════════════════════
//  Games/GamesManager.cs — LittleBrother game-detection subsystem (optimized)
//
//  Detects when a child process is actively playing a game, while AVOIDING
//  false positives from:
//      • Engine editors  (Unity, Unreal, Godot, GameMaker, CryEngine, …)
//      • 3D / DCC tools  (Blender, Maya, 3ds Max, Houdini, ZBrush, …)
//      • GPU-accelerated apps  (browsers, video players, OBS, …)
//
//  Detection pipeline (first match wins):
//      1. Process matches a known EDITOR / dev tool                 → not a game
//      2. Process disk layout matches a SHIPPED GAME for known engine → game
//      3. DLL heuristic scoring                                     → game iff score ≥ threshold
//
//  ETW Present events and graphics-API DLLs are necessary but NOT sufficient
//  conditions for being a game.  Treating them as sufficient was the bug
//  that flagged Unity Editor, Blender, etc. as games.
//
//  Public surface kept identical to the previous version (GamesManager
//  constructor, GameDetectionUpdater, PlayTime, KillAll) so NodeManager.cs
//  does not need to change.
// ════════════════════════════════════════════════════════════════════════════

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;
using Microsoft.Diagnostics.Tracing.Session;
using UsingProtobuf;

namespace Games
{
    // ────────────────────────────────────────────────────────────────────────
    //  PUBLIC DATA TYPES
    // ────────────────────────────────────────────────────────────────────────

    public enum EngineKind { Unknown, Editor, ShippedGame }

    public class GameAnalysisResult
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = "";
        public bool IsGame { get; set; }
        public int Score { get; set; }
        public string Confidence { get; set; } = "Low";
        public EngineKind EngineKind { get; set; } = EngineKind.Unknown;
        public string EngineName { get; set; } = "";
        public List<string> DetectionReasons { get; set; } = new();
        public List<string> GraphicsAPIs { get; set; } = new();
        public List<string> GameEngines { get; set; } = new();
        public List<string> GameInputDLLs { get; set; } = new();
        public List<string> GamePlatformDLLs { get; set; } = new();
        public List<string> AntiCheatSystems { get; set; } = new();
        public string ErrorMessage { get; set; } = "";
    }

    public class DetectedGame
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = "";
        public DateTime DetectedAt { get; set; }
        public int Score { get; set; }
        public string Confidence { get; set; } = "";
        public string EngineName { get; set; } = "";
        public List<string> GraphicsAPIs { get; set; } = new();
        public List<string> GameEngines { get; set; } = new();
        public List<string> GamePlatformDLLs { get; set; } = new();
        public List<string> GameInputDLLs { get; set; } = new();
        public List<string> AntiCheatSystems { get; set; } = new();

        public TimeSpan GetPlaytime() => DateTime.Now - DetectedAt;

        public bool IsRunning()
        {
            try { using var _ = Process.GetProcessById(ProcessId); return true; }
            catch { return false; }
        }
    }

    public class GameDetectedEventArgs : EventArgs
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = "";
        public string DetectionMethod { get; set; } = "";
        public string EngineName { get; set; } = "";
    }

    public class GameExitedEventArgs : EventArgs
    {
        public int ProcessId { get; set; }
    }

    // ────────────────────────────────────────────────────────────────────────
    //  ENGINE-SIGNATURE CATALOG
    //
    //  One entry per engine.  Each entry can carry up to five orthogonal
    //  signals; the lookup checks them in priority order.  Easy to extend —
    //  just append to BuildCatalog().
    // ────────────────────────────────────────────────────────────────────────

    internal sealed class EngineSignature
    {
        public string EngineName { get; init; } = "";

        /// <summary>Process names (without .exe) that are EDITORS.</summary>
        public string[] EditorProcessNames { get; init; } = Array.Empty<string>();

        /// <summary>DLLs only ever loaded by the editor, never by a shipped game.</summary>
        public string[] EditorOnlyModules { get; init; } = Array.Empty<string>();

        /// <summary>FileVersionInfo.CompanyName values that mark the editor.</summary>
        public string[] EditorCompanyNames { get; init; } = Array.Empty<string>();

        /// <summary>Substrings of the install path that identify the editor.</summary>
        public string[] EditorPathFragments { get; init; } = Array.Empty<string>();

        /// <summary>
        /// Returns true if the process's on-disk layout matches a SHIPPED game
        /// built with this engine (positive game signal).
        /// </summary>
        public Func<Process, bool>? ShippedGameLayoutCheck { get; init; }
    }

    internal static class EngineCatalog
    {
        public static readonly EngineSignature[] All = BuildCatalog();

        private static EngineSignature[] BuildCatalog() => new[]
        {
            // ── Unity ─────────────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName          = "Unity",
                EditorProcessNames  = new[] { "Unity", "UnityHub", "Unity Hub",
                                              "UnityCrashHandler64", "UnityCrashHandler32" },
                EditorOnlyModules   = new[] { "unityeditor.dll" },
                EditorCompanyNames  = new[] { "Unity Technologies", "Unity Technologies ApS" },
                EditorPathFragments = new[] { @"\Unity\Hub\Editor\", @"\Unity\Editor\" },
                // Shipped Unity game: UnityPlayer.dll AND <ExeName>_Data\ next to the exe.
                ShippedGameLayoutCheck = p =>
                    HasSiblingFile(p, "UnityPlayer.dll") &&
                    HasSiblingDirectory(p, p.ProcessName + "_Data"),
            },

            // ── Unreal Engine 4 / 5 ───────────────────────────────────────────
            new EngineSignature
            {
                EngineName          = "Unreal Engine",
                EditorProcessNames  = new[] { "UnrealEditor", "UE4Editor", "UE5Editor" },
                EditorOnlyModules   = new[] { "unrealed.dll", "ue4editor-core.dll",
                                              "ue5editor-core.dll", "unrealeditor-core.dll",
                                              "unrealeditor-unrealed.dll" },
                EditorCompanyNames  = new[] { "Epic Games, Inc.", "Epic Games" },
                EditorPathFragments = new[] { @"\Epic Games\UE_", @"\UnrealEngine\Engine\Binaries\" },
                // Shipped UE game: <Name>-Win64-Shipping.exe (or Win32)
                ShippedGameLayoutCheck = p =>
                    p.ProcessName.EndsWith("-Win64-Shipping", StringComparison.OrdinalIgnoreCase) ||
                    p.ProcessName.EndsWith("-Win32-Shipping", StringComparison.OrdinalIgnoreCase),
            },

            // ── Godot ─────────────────────────────────────────────────────────
            //   Editor and exported game share a binary, so detection is
            //   best-effort: process name "Godot*" with no .pck sibling = editor;
            //   anything with a .pck sibling = shipped game.
            new EngineSignature
            {
                EngineName         = "Godot",
                EditorProcessNames = new[] { "Godot", "Godot_v3", "Godot_v4",
                                             "Godot_v3.x_win64", "Godot_v4.x_win64" },
                EditorCompanyNames = new[] { "Godot Engine contributors" },
                ShippedGameLayoutCheck = p =>
                    HasSiblingFileMatching(p, "*.pck") &&
                    !p.ProcessName.StartsWith("Godot", StringComparison.OrdinalIgnoreCase),
            },

            // ── GameMaker Studio ──────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "GameMaker Studio",
                EditorProcessNames = new[] { "GameMakerStudio", "GameMakerStudio2",
                                             "GameMaker", "GameMaker-Studio" },
                EditorCompanyNames = new[] { "YoYo Games Ltd", "YoYo Games" },
                // Shipped GameMaker game: data.win next to the exe.
                ShippedGameLayoutCheck = p => HasSiblingFile(p, "data.win"),
            },

            // ── CryEngine ─────────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "CryEngine",
                EditorProcessNames = new[] { "Sandbox", "CryEngineSandbox" },
                EditorOnlyModules  = new[] { "cryeditor.dll", "crysandbox.dll" },
                EditorCompanyNames = new[] { "Crytek GmbH" },
            },

            // ── O3DE / Lumberyard ─────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "O3DE / Lumberyard",
                EditorProcessNames = new[] { "O3DEEditor" },  // bare "Editor" too generic
                EditorOnlyModules  = new[] { "aztoolsframework.dll", "lyzardsdk.dll" },
            },

            // ── RPG Maker MV/MZ ───────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "RPG Maker MV/MZ",
                EditorProcessNames = new[] { "RPGMV", "RPGMZ" },
                // Shipped RPG Maker MV/MZ game: www/ folder OR package.json next to exe.
                ShippedGameLayoutCheck = p =>
                    HasSiblingDirectory(p, "www") || HasSiblingFile(p, "package.json"),
            },

            // ── Ren'Py ────────────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Ren'Py",
                EditorProcessNames = new[] { "renpy" },
                // Shipped Ren'Py game: game\*.rpa sibling files
                ShippedGameLayoutCheck = p =>
                    HasSiblingDirectory(p, "game") &&
                    HasSiblingFileMatching(p, Path.Combine("game", "*.rpa")),
            },

            // ── Defold ────────────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Defold",
                EditorProcessNames = new[] { "Defold" },
                EditorOnlyModules  = new[] { "defold.jar" },
            },

            // ── Stride / Xenko ────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Stride / Xenko",
                EditorProcessNames = new[] { "Stride.GameStudio", "Xenko.GameStudio" },
            },

            // ── Cocos Creator ─────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Cocos Creator",
                EditorProcessNames = new[] { "CocosCreator" },
            },

            // ── Source / Hammer ───────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Source / Hammer",
                EditorProcessNames = new[] { "hammer" },
                EditorOnlyModules  = new[] { "hammer_dll.dll" },
            },

            // ── Roblox Studio ─────────────────────────────────────────────────
            new EngineSignature
            {
                EngineName         = "Roblox",
                EditorProcessNames = new[] { "RobloxStudioBeta", "RobloxStudio" },
                EditorOnlyModules  = new[] { "robloxstudio.dll" },
            },

            // ── 3D / content-creation tools (not engines, but they load
            //    Mono/DXGI/D3D and would otherwise trip the heuristics) ─────────
            new EngineSignature
            {
                EngineName         = "Blender",
                EditorProcessNames = new[] { "blender", "blender-launcher" },
                EditorCompanyNames = new[] { "Blender Foundation", "Stichting Blender Foundation" },
            },
            new EngineSignature
            {
                EngineName         = "Autodesk Maya",
                EditorProcessNames = new[] { "maya" },
                EditorCompanyNames = new[] { "Autodesk", "Autodesk Inc." },
            },
            new EngineSignature
            {
                EngineName         = "Autodesk 3ds Max",
                EditorProcessNames = new[] { "3dsmax" },
            },
            new EngineSignature
            {
                EngineName         = "SideFX Houdini",
                EditorProcessNames = new[] { "houdini", "houdinifx", "houdinicore" },
            },
            new EngineSignature
            {
                EngineName         = "ZBrush",
                EditorProcessNames = new[] { "ZBrush" },
            },
            new EngineSignature
            {
                EngineName         = "Substance",
                EditorProcessNames = new[] { "Substance Painter", "Substance Designer", "Adobe Substance 3D Painter" },
            },
            new EngineSignature
            {
                EngineName         = "RenderDoc",
                EditorProcessNames = new[] { "RenderDoc", "qrenderdoc" },
            },
        };

        // ── Layout-check helpers ─────────────────────────────────────────────
        private static string? ExeDirectory(Process p)
        {
            try { return Path.GetDirectoryName(p.MainModule?.FileName); }
            catch { return null; }
        }

        public static bool HasSiblingFile(Process p, string fileName)
        {
            string? dir = ExeDirectory(p);
            return dir != null && File.Exists(Path.Combine(dir, fileName));
        }

        public static bool HasSiblingDirectory(Process p, string dirName)
        {
            string? dir = ExeDirectory(p);
            return dir != null && Directory.Exists(Path.Combine(dir, dirName));
        }

        public static bool HasSiblingFileMatching(Process p, string pattern)
        {
            string? dir = ExeDirectory(p);
            if (dir == null) return false;
            try
            {
                string searchDir = dir;
                string searchPattern = pattern;
                int sep = pattern.IndexOfAny(new[] { '/', '\\' });
                if (sep >= 0)
                {
                    searchDir = Path.Combine(dir, pattern.Substring(0, sep));
                    searchPattern = pattern.Substring(sep + 1);
                    if (!Directory.Exists(searchDir)) return false;
                }
                return Directory.EnumerateFiles(searchDir, searchPattern, SearchOption.TopDirectoryOnly).Any();
            }
            catch { return false; }
        }
    }

    // ────────────────────────────────────────────────────────────────────────
    //  DLL CATALOGS  — used by the heuristic-scoring fallback path
    // ────────────────────────────────────────────────────────────────────────

    internal static class ModuleCatalog
    {
        // Exact-match sets (case-insensitive)
        public static readonly HashSet<string> GraphicsAPIs = new(StringComparer.OrdinalIgnoreCase)
        {
            "d3d9.dll", "d3d10.dll", "d3d10_1.dll", "d3d11.dll", "d3d12.dll",
            "dxgi.dll", "ddraw.dll",
            "opengl32.dll", "nvoglv32.dll", "nvoglv64.dll",
            "atioglxx.dll", "ig4icd32.dll", "ig4icd64.dll",
            "vulkan-1.dll",
        };

        // Substrings used for graphics matching (catches d3d11_4.dll etc.)
        public static readonly string[] GraphicsAPISubstrings =
        {
            "d3d9", "d3d10", "d3d11", "d3d12", "dxgi", "ddraw",
            "opengl32", "nvoglv", "atioglxx", "vulkan-1",
        };

        public static readonly HashSet<string> GameInputs = new(StringComparer.OrdinalIgnoreCase)
        {
            "xinput1_3.dll", "xinput1_4.dll", "xinput9_1_0.dll",
            "dinput8.dll", "dinput.dll",
        };

        public static readonly HashSet<string> GamePlatforms = new(StringComparer.OrdinalIgnoreCase)
        {
            "steam_api.dll", "steam_api64.dll",
            "galaxy.dll", "galaxy64.dll",
            "eossdk-win64-shipping.dll", "eossdk-win32-shipping.dll",
            "uplay_r1_loader.dll",  "uplay_r1_loader64.dll",
            "uplay_r2_loader.dll",  "uplay_r2_loader64.dll",
            "origin.dll", "battlenet.dll",
        };

        public static readonly HashSet<string> AntiCheats = new(StringComparer.OrdinalIgnoreCase)
        {
            "easyanticheat.exe", "eac_launcher.dll", "eaclient.dll", "easyanticheat_x64.dll",
            "battleye.dll", "beclient.dll", "beservice.exe", "bedaisy.sys",
            "vgc.sys", "vgk.sys",
            "gameguard.des", "npggnt.des", "npgg.sys",
            "faceitservice.exe", "denuvo.dll",
            "xigncode.dll", "xigncode.exe",
            "pnkbstra.exe", "pnkbstrb.exe",
            "ricochet.sys", "battlestate.dll",
            "mhyprot2.sys", "mhyprot3.sys",
        };

        // Engine-runtime DLL hints — present in BOTH editors and shipped games
        // of the engine.  Soft signal only; the editor blocklist above is the
        // real filter for editor false positives.
        public static readonly string[] GameEngineSubstrings =
        {
            "unityplayer.dll", "mono-2.0-bdwgc.dll",
            "ue4-", "ue5-", "unrealengine",
            "lwjgl", "jinput-dx8.dll", "jinput-raw.dll",
            "yoyorunner",
            "tier0.dll", "vstdlib.dll", "materialsystem.dll", "studiorender.dll",
            "cryengine", "crysystem",
            "rgss", "rpgvxace",
            "nw.dll",
            "monogame", "microsoft.xna",
            "sdl2.dll", "sdl.dll",
        };

        // Process names that must never be considered games
        public static readonly HashSet<string> AlwaysSkipProcessNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "dwm", "conhost", "csrss", "smss", "wininit", "winlogon",
            "services", "lsass", "fontdrvhost", "explorer", "svchost",
            "runtimebroker", "searchhost", "searchindexer",
        };
    }

    internal static class Scoring
    {
        public const int GraphicsApiPoints = 10;
        public const int GameEnginePoints = 50;
        public const int GameInputPoints = 40;
        public const int GamePlatformPoints = 60;
        public const int AntiCheatPoints = 60;
        public const int ActivePresentPoints = 30;
        public const int MinScoreOneIndicator = 60;
        public const int MinScoreTwoIndicators = 60;
    }

    // ────────────────────────────────────────────────────────────────────────
    //  CORE DETECTOR
    // ────────────────────────────────────────────────────────────────────────

    public sealed class GameDetector : IDisposable
    {
        private TraceEventSession? _etwSession;
        private TraceEventSession? _kernelSession;

        // ConcurrentDictionary used as a thread-safe set — value is ignored.
        private readonly ConcurrentDictionary<int, byte> _presentingProcesses = new();
        private readonly ConcurrentDictionary<int, DetectedGame> _detectedGames = new();
        private readonly ConcurrentDictionary<int, EngineKind> _verdictCache = new();
        private volatile bool _disposed;

        public event EventHandler<GameDetectedEventArgs>? GameDetected;
        public event EventHandler<GameExitedEventArgs>? GameExited;

        // ── Public query API ─────────────────────────────────────────────────
        public List<DetectedGame> GetActiveGames() => _detectedGames.Values.ToList();
        public int GetActiveGameCount() => _detectedGames.Count;
        public bool IsGameRunning(int pid) => _detectedGames.ContainsKey(pid);
        public DetectedGame? GetGameDetails(int pid) =>
            _detectedGames.TryGetValue(pid, out var g) ? g : null;

        // ── Lifecycle ────────────────────────────────────────────────────────
        public void StartMonitoring()
        {
            if (_etwSession != null || _kernelSession != null)
                throw new InvalidOperationException("Monitoring already started");

            Task.Run(StartETWMonitoring);
            Task.Run(StartKernelMonitoring);
        }

        public void Dispose()
        {
            _disposed = true;
            try { _etwSession?.Dispose(); } catch { }
            try { _kernelSession?.Dispose(); } catch { }
            _etwSession = null;
            _kernelSession = null;
        }

        // ── ETW (frame-presentation) monitoring ──────────────────────────────
        private void StartETWMonitoring()
        {
            try
            {
                _etwSession = new TraceEventSession("GameDetectorETW_" + Guid.NewGuid());
                _etwSession.EnableProvider("Microsoft-Windows-DXGI");
                _etwSession.EnableProvider("Microsoft-Windows-D3D9");
                _etwSession.Source.Dynamic.All += OnETWPresentEvent;
                Console.WriteLine("[GameDetector] ETW frame-present monitoring started.");
                _etwSession.Source.Process();   // blocks until session disposed
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("[GameDetector] ERROR: Administrator privileges required for ETW.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GameDetector] ETW error: {ex.Message}");
            }
        }

        // ── Kernel ETW (process start/stop) monitoring ───────────────────────
        private void StartKernelMonitoring()
        {
            try
            {
                const string sessionName = "GameDetectorKernel";

                // Stop any leftover session from a previous run
                try { using var leftover = new TraceEventSession(sessionName); leftover.Stop(); }
                catch { }

                _kernelSession = new TraceEventSession(sessionName);
                _kernelSession.EnableKernelProvider(KernelTraceEventParser.Keywords.Process);

                var parser = _kernelSession.Source.Kernel;
                parser.ProcessStart += OnProcessStart;
                parser.ProcessStop += OnProcessStop;

                Console.WriteLine("[GameDetector] Kernel process monitoring started.");
                _kernelSession.Source.Process();   // blocks until session disposed
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("[GameDetector] ERROR: Administrator privileges required for kernel ETW.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GameDetector] Kernel ETW error: {ex.Message}");
            }
        }

        // ── Event handlers ───────────────────────────────────────────────────
        private void OnETWPresentEvent(TraceEvent data)
        {
            // Cheap filter on the ETW hot path
            string? opcode = data.OpcodeName;
            string? task = data.TaskName;
            bool isPresent =
                (opcode != null && opcode.Contains("Present")) ||
                (task != null && task.Contains("Present"));
            if (!isPresent) return;

            int pid = data.ProcessID;
            if (pid <= 4) return;                          // System / Idle
            string name = data.ProcessName ?? "";
            if (string.IsNullOrEmpty(name)) return;
            if (ModuleCatalog.AlwaysSkipProcessNames.Contains(name)) return;

            // Only schedule analysis the FIRST time we see Present for this PID.
            // ETW Present alone is NOT sufficient — Blender, Unity Editor,
            // browsers and video players all fire it too.  We run the full
            // analyzer off-thread; it will either confirm or quietly drop.
            if (!_presentingProcesses.TryAdd(pid, 0)) return;

            Task.Run(() => AnalyzeAndReport(pid, "ETW Frame Presentation"));
        }

        private void OnProcessStart(ProcessTraceData data)
        {
            int pid = data.ProcessID;
            string name = data.ProcessName ?? "";
            if (pid <= 4 || string.IsNullOrEmpty(name)) return;
            if (ModuleCatalog.AlwaysSkipProcessNames.Contains(name)) return;

            // Some games are slow to load their graphics DLLs; retry with
            // progressive back-off for up to ~60 s.
            Task.Run(() =>
            {
                Thread.Sleep(500);   // let basic DLLs load
                AnalyzeAndReportWithRetry(pid, "New Process Launch");
            });
        }

        private void OnProcessStop(ProcessTraceData data)
        {
            int pid = data.ProcessID;
            _presentingProcesses.TryRemove(pid, out _);
            _verdictCache.TryRemove(pid, out _);

            if (_detectedGames.TryRemove(pid, out var info))
            {
                var playtime = DateTime.Now - info.DetectedAt;
                Console.WriteLine($"❌ Game exited: {info.ProcessName} (PID: {pid}) — Playtime: {FormatPlaytime(playtime)}");
                GameExited?.Invoke(this, new GameExitedEventArgs { ProcessId = pid });
            }
        }

        // ── Analysis pipeline ────────────────────────────────────────────────
        private static readonly int[] _retryDelaysMs =
            { 500, 1000, 2000, 3000, 3000, 5000, 5000, 5000, 5000, 10000, 10000, 10000 };

        private void AnalyzeAndReportWithRetry(int pid, string source)
        {
            foreach (int delay in _retryDelaysMs)
            {
                if (_disposed) return;
                Thread.Sleep(delay);
                try
                {
                    if (AnalyzeAndReport(pid, source)) return;   // verdict reached
                    if (!IsProcessRunning(pid)) return;  // process gone
                }
                catch (ArgumentException) { return; }            // process gone
            }
        }

        /// <summary>
        /// Returns <c>true</c> when a final verdict was reached for the process
        /// (either confirmed game or confirmed not-a-game).  Returns
        /// <c>false</c> when the process needs more time (graphics still
        /// loading) — caller's retry loop will reschedule.
        /// </summary>
        private bool AnalyzeAndReport(int pid, string source)
        {
            // Cache hit short-circuit
            if (_verdictCache.TryGetValue(pid, out var cached))
                return cached != EngineKind.Unknown || _detectedGames.ContainsKey(pid);

            GameAnalysisResult result;
            try
            {
                using var proc = Process.GetProcessById(pid);
                result = AnalyzeProcess(proc);
            }
            catch (ArgumentException) { return true; }   // process exited
            catch (InvalidOperationException) { return true; }

            // 1. Editor / dev-tool → never a game
            if (result.EngineKind == EngineKind.Editor)
            {
                _verdictCache[pid] = EngineKind.Editor;
                return true;
            }

            // 2. Confirmed shipped game via on-disk layout
            if (result.EngineKind == EngineKind.ShippedGame)
            {
                ReportGame(result, source);
                return true;
            }

            // 3. Heuristic-scoring path
            if (result.IsGame)
            {
                ReportGame(result, source);
                return true;
            }

            // Final not-a-game only if we had graphics APIs to judge with —
            // otherwise the caller's retry loop will give graphics DLLs more
            // time to load.
            if (result.GraphicsAPIs.Any())
            {
                _verdictCache[pid] = EngineKind.Unknown;
                return true;
            }
            return false;
        }

        private void ReportGame(GameAnalysisResult result, string source)
        {
            var game = new DetectedGame
            {
                ProcessId = result.ProcessId,
                ProcessName = result.ProcessName,
                DetectedAt = DateTime.Now,
                Score = result.Score,
                Confidence = result.Confidence,
                EngineName = result.EngineName,
                GraphicsAPIs = result.GraphicsAPIs.ToList(),
                GameEngines = result.GameEngines.ToList(),
                GamePlatformDLLs = result.GamePlatformDLLs.ToList(),
                GameInputDLLs = result.GameInputDLLs.ToList(),
                AntiCheatSystems = result.AntiCheatSystems.ToList(),
            };

            _detectedGames[result.ProcessId] = game;
            _verdictCache[result.ProcessId] = EngineKind.ShippedGame;

            Console.WriteLine($"🎮 GAME DETECTED: {result.ProcessName} (PID: {result.ProcessId})");
            Console.WriteLine($"   Source: {source}");
            if (!string.IsNullOrEmpty(result.EngineName))
                Console.WriteLine($"   Engine: {result.EngineName}");
            Console.WriteLine($"   Score:  {result.Score} ({result.Confidence})");
            if (result.DetectionReasons.Any())
                Console.WriteLine($"   Why:    {string.Join(" | ", result.DetectionReasons)}");

            GameDetected?.Invoke(this, new GameDetectedEventArgs
            {
                ProcessId = result.ProcessId,
                ProcessName = result.ProcessName,
                DetectionMethod = source,
                EngineName = result.EngineName,
            });
        }

        // ── Analysis core (public) ───────────────────────────────────────────
        public GameAnalysisResult AnalyzeProcess(int pid)
        {
            try
            {
                using var proc = Process.GetProcessById(pid);
                return AnalyzeProcess(proc);
            }
            catch (Exception ex)
            {
                return new GameAnalysisResult
                {
                    ProcessId = pid,
                    IsGame = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public GameAnalysisResult AnalyzeProcess(Process process)
        {
            var r = new GameAnalysisResult
            {
                ProcessId = process.Id,
                ProcessName = process.ProcessName,
            };

            // 1. Single-pass module snapshot (replaces 4–5 separate iterations
            //    of process.Modules in the original code).
            var modules = SnapshotModuleNames(process);

            // 2. Identify engine / editor / shipped-game layout
            var (kind, engineName) = IdentifyEngine(process, modules);
            r.EngineKind = kind;
            r.EngineName = engineName;

            if (kind == EngineKind.Editor)
            {
                r.IsGame = false;
                r.Confidence = "Not a Game";
                r.DetectionReasons.Add($"Identified as {engineName} editor / dev tool");
                return r;
            }

            if (kind == EngineKind.ShippedGame)
            {
                r.IsGame = true;
                r.Score = 100;
                r.Confidence = "Very High";
                r.DetectionReasons.Add($"Shipped {engineName} game layout confirmed on disk");
                FillIndicators(r, modules);     // populate details for UI
                return r;
            }

            // 3. Heuristic-scoring fallback
            FillIndicators(r, modules);
            ScoreIndicators(r);

            // 4. ETW Present contribution
            if (_presentingProcesses.ContainsKey(process.Id))
            {
                r.Score += Scoring.ActivePresentPoints;
                r.DetectionReasons.Add("Actively presenting frames (ETW)");
            }

            // 5. Decide
            DecideIsGame(r);
            return r;
        }

        // ── Engine identification ────────────────────────────────────────────
        private static (EngineKind kind, string name) IdentifyEngine(
            Process p, HashSet<string> modules)
        {
            string procName = p.ProcessName;
            string? company = SafeGet(() => p.MainModule?.FileVersionInfo?.CompanyName);
            string? path = SafeGet(() => p.MainModule?.FileName);

            foreach (var sig in EngineCatalog.All)
            {
                // a) Editor-only module — strongest signal
                if (sig.EditorOnlyModules.Length > 0)
                {
                    foreach (var m in sig.EditorOnlyModules)
                        if (modules.Contains(m))
                            return (EngineKind.Editor, sig.EngineName);
                }

                // b) Editor process name
                if (sig.EditorProcessNames.Length > 0)
                {
                    foreach (var n in sig.EditorProcessNames)
                    {
                        if (!n.Equals(procName, StringComparison.OrdinalIgnoreCase)) continue;

                        // Engines where editor and runtime share a binary
                        // (Godot, Ren'Py) — check shipped layout first.
                        if (sig.ShippedGameLayoutCheck != null &&
                            Safe(() => sig.ShippedGameLayoutCheck!(p)))
                            return (EngineKind.ShippedGame, sig.EngineName);

                        return (EngineKind.Editor, sig.EngineName);
                    }
                }

                // c) Editor company name (only if shipped layout doesn't match
                //    — built games usually overwrite CompanyName to the studio
                //    but we play it safe).
                if (sig.EditorCompanyNames.Length > 0 && company != null)
                {
                    foreach (var c in sig.EditorCompanyNames)
                    {
                        if (!company.Equals(c, StringComparison.OrdinalIgnoreCase)) continue;

                        if (sig.ShippedGameLayoutCheck != null &&
                            Safe(() => sig.ShippedGameLayoutCheck!(p)))
                            return (EngineKind.ShippedGame, sig.EngineName);

                        return (EngineKind.Editor, sig.EngineName);
                    }
                }

                // d) Editor install-path fragment
                if (sig.EditorPathFragments.Length > 0 && path != null)
                {
                    foreach (var frag in sig.EditorPathFragments)
                        if (path.IndexOf(frag, StringComparison.OrdinalIgnoreCase) >= 0)
                            return (EngineKind.Editor, sig.EngineName);
                }

                // e) Positive shipped-game layout (no editor signals matched)
                if (sig.ShippedGameLayoutCheck != null &&
                    Safe(() => sig.ShippedGameLayoutCheck!(p)))
                    return (EngineKind.ShippedGame, sig.EngineName);
            }

            return (EngineKind.Unknown, "");
        }

        // ── Indicator extraction (single pass over the snapshot) ─────────────
        private static void FillIndicators(GameAnalysisResult r, HashSet<string> modules)
        {
            foreach (var m in modules)
            {
                // Graphics: substring match (catches d3d11_4.dll, vulkan-1-999-…, …)
                if (r.GraphicsAPIs.Count == 0 || !ContainsAny(r.GraphicsAPIs, m))
                {
                    foreach (var stem in ModuleCatalog.GraphicsAPISubstrings)
                        if (m.IndexOf(stem, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            r.GraphicsAPIs.Add(m);
                            break;
                        }
                }

                // Exact-match catalogs
                if (ModuleCatalog.GameInputs.Contains(m)) r.GameInputDLLs.Add(m);
                if (ModuleCatalog.GamePlatforms.Contains(m)) r.GamePlatformDLLs.Add(m);
                if (ModuleCatalog.AntiCheats.Contains(m)) r.AntiCheatSystems.Add(m);

                // Engine substrings
                foreach (var hint in ModuleCatalog.GameEngineSubstrings)
                    if (m.IndexOf(hint, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        r.GameEngines.Add(hint);
                        break;
                    }
            }

            r.GraphicsAPIs = r.GraphicsAPIs.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            r.GameEngines = r.GameEngines.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            r.GameInputDLLs = r.GameInputDLLs.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            r.GamePlatformDLLs = r.GamePlatformDLLs.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            r.AntiCheatSystems = r.AntiCheatSystems.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static bool ContainsAny(List<string> haystack, string needle)
        {
            foreach (var h in haystack)
                if (h.Equals(needle, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static void ScoreIndicators(GameAnalysisResult r)
        {
            if (r.GraphicsAPIs.Any())
            {
                r.Score += Scoring.GraphicsApiPoints;
                r.DetectionReasons.Add($"Graphics API: {string.Join(", ", r.GraphicsAPIs)}");
            }
            if (r.GameEngines.Any())
            {
                r.Score += Scoring.GameEnginePoints;
                r.DetectionReasons.Add($"Engine hint: {string.Join(", ", r.GameEngines)}");
            }
            if (r.GameInputDLLs.Any())
            {
                r.Score += Scoring.GameInputPoints;
                r.DetectionReasons.Add($"Controller input: {string.Join(", ", r.GameInputDLLs)}");
            }
            if (r.GamePlatformDLLs.Any())
            {
                r.Score += Scoring.GamePlatformPoints;
                r.DetectionReasons.Add($"Game platform: {string.Join(", ", r.GamePlatformDLLs)}");
            }
            if (r.AntiCheatSystems.Any())
            {
                r.Score += Scoring.AntiCheatPoints;
                r.DetectionReasons.Add($"Anti-cheat: {string.Join(", ", r.AntiCheatSystems)}");
            }
        }

        private static void DecideIsGame(GameAnalysisResult r)
        {
            // Absolute rule #1: no graphics API → cannot be a game
            if (!r.GraphicsAPIs.Any())
            {
                r.IsGame = false;
                r.Confidence = "Not a Game";
                r.DetectionReasons.Add("No graphics API loaded");
                return;
            }

            int specific = 0;
            if (r.GameEngines.Any()) specific++;
            if (r.GameInputDLLs.Any()) specific++;
            if (r.GamePlatformDLLs.Any()) specific++;
            if (r.AntiCheatSystems.Any()) specific++;

            // Absolute rule #2: no gaming-specific indicator → not a game
            // (graphics+ETW alone catches Blender, browsers, video players …)
            if (specific == 0)
            {
                r.IsGame = false;
                r.Confidence = "Not a Game";
                r.DetectionReasons.Add("Graphics present but no game-specific indicator");
                return;
            }

            int threshold = specific >= 2 ? Scoring.MinScoreTwoIndicators
                                          : Scoring.MinScoreOneIndicator;
            r.IsGame = r.Score >= threshold;
            r.Confidence = r.Score switch
            {
                >= 100 => "Very High",
                >= 85 => "High",
                >= 70 => "Medium",
                _ => "Low",
            };
        }

        // ── Module snapshot (single enumeration, bitness-aware fallback) ─────
        private static HashSet<string> SnapshotModuleNames(Process p)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (ProcessModule m in p.Modules)
                    if (!string.IsNullOrEmpty(m.ModuleName))
                        set.Add(m.ModuleName);
            }
            catch (Win32Exception)
            {
                // 32-bit vs 64-bit mismatch or access denied — fall back to a
                // hint for known runtimes that we still want to recognize.
                AddJavaFallbackHints(p, set);
            }
            catch (InvalidOperationException)
            {
                // Process exited mid-enumeration
            }
            catch
            {
                AddJavaFallbackHints(p, set);
            }
            return set;
        }

        private static void AddJavaFallbackHints(Process p, HashSet<string> set)
        {
            string n = p.ProcessName.ToLowerInvariant();
            if (n.Contains("java") || n.Contains("javaw") || n.Contains("minecraft"))
            {
                set.Add("opengl32.dll");
                set.Add("lwjgl");
            }
        }

        // ── Misc helpers ─────────────────────────────────────────────────────
        private static T? SafeGet<T>(Func<T?> fn) where T : class
        {
            try { return fn(); } catch { return null; }
        }
        private static bool Safe(Func<bool> fn)
        {
            try { return fn(); } catch { return false; }
        }
        private static bool IsProcessRunning(int pid)
        {
            try { using var _ = Process.GetProcessById(pid); return true; }
            catch { return false; }
        }
        internal static string FormatPlaytime(TimeSpan t) =>
            t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" :
            t.TotalMinutes >= 1 ? $"{(int)t.TotalMinutes}m {t.Seconds}s" :
                                  $"{t.Seconds}s";
    }

    // ────────────────────────────────────────────────────────────────────────
    //  PUBLIC WRAPPER  — used by NodeManager.cs.
    //  Signature kept identical: parameterless ctor, GameDetectionUpdater(),
    //  PlayTime(int), KillAll().
    // ────────────────────────────────────────────────────────────────────────

    public class GamesManager
    {
        private static readonly Stopwatch _playSession = new();
        private static readonly GameDetector _detector = new();
        private static readonly object _initLock = new();
        private static volatile bool _initialized;
        private static readonly CancellationTokenSource _cts = new();

        public GamesManager() { }

        public void GameDetectionUpdater()
        {
            lock (_initLock)
            {
                if (_initialized)
                {
                    Console.WriteLine("[GamesManager] Already running — ignoring repeat init.");
                    return;
                }
                _initialized = true;
            }

            Console.WriteLine("Initializing Games Manager…");

            _detector.GameDetected += (_, e) =>
            {
                if (!_playSession.IsRunning) _playSession.Start();
                string engine = string.IsNullOrEmpty(e.EngineName) ? "" : $" [{e.EngineName}]";
                Console.WriteLine($"🎮 {e.ProcessName} (PID: {e.ProcessId}){engine}  via {e.DetectionMethod}");
            };

            _detector.GameExited += (_, e) =>
            {
                if (_detector.GetActiveGameCount() == 0 && _playSession.IsRunning)
                {
                    _playSession.Stop();
                    Console.WriteLine($"   Play session length: {_playSession.Elapsed.TotalSeconds:F1} s");
                }
            };

            _detector.StartMonitoring();

            Console.WriteLine("========================================");
            Console.WriteLine("✓ Real-time monitoring is ACTIVE");
            Console.WriteLine("  • Watching for new game launches");
            Console.WriteLine("  • Tracking game exits");
            Console.WriteLine("  • Filtering engine editors / dev tools");
            Console.WriteLine("========================================");

            // Periodic active-games dump (replaces the busy-wait of the original)
            _ = Task.Run(async () =>
            {
                while (!_cts.IsCancellationRequested)
                {
                    try { await Task.Delay(5000, _cts.Token); }
                    catch (OperationCanceledException) { return; }

                    var active = _detector.GetActiveGames();
                    if (active.Count == 0) continue;

                    Console.WriteLine($"\n--- ACTIVE GAMES ({active.Count}) ---");
                    foreach (var g in active)
                    {
                        string engine = string.IsNullOrEmpty(g.EngineName) ? "" : $" — {g.EngineName}";
                        Console.WriteLine($"  • {g.ProcessName} (PID: {g.ProcessId}){engine} — {GameDetector.FormatPlaytime(g.GetPlaytime())}");
                    }
                    Console.WriteLine("----------------------------\n");
                }
            }, _cts.Token);

            // Block this thread.  NodeManager calls GameDetectionUpdater on a
            // dedicated thread that is supposed to never return.
            try { _cts.Token.WaitHandle.WaitOne(); }
            catch (OperationCanceledException) { }
        }

        public bool PlayTime(int seconds) =>
            _detector.GetActiveGameCount() > 0 &&
            _playSession.Elapsed.TotalSeconds > seconds;

        public ProtobufMessage KillAll()
        {
            foreach (var g in _detector.GetActiveGames())
            {
                try
                {
                    Console.WriteLine($"Killing {g.ProcessName} (PID: {g.ProcessId})");
                    using var p = Process.GetProcessById(g.ProcessId);
                    p.Kill(entireProcessTree: true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   Kill failed for PID {g.ProcessId}: {ex.Message}");
                }
            }
            return new ProtobufMessage { ProtobufType = "null", ProtobufData = null };
        }
    }
}