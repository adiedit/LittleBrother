using System.Diagnostics;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Games
{

    /// <summary>
    /// Complete game detection system using ETW and DLL analysis
    /// NuGet: Install-Package Microsoft.Diagnostics.Tracing.TraceEvent
    /// Requires Administrator privileges for ETW
    /// </summary>
    public class GameDetector : IDisposable
    {
        private TraceEventSession _etwSession;
        private TraceEventSession _kernelSession;  // NEW: For process start/stop monitoring
        private readonly HashSet<int> _activeGameProcesses = new();
        private readonly Dictionary<int, DetectedGame> _detectedGames = new();  // NEW: Full game info
        private readonly object _lock = new();

        // Game Controller/Input DLLs (games use these, modeling software doesn't)
        private static readonly string[] GameInputDLLs =
        {
            "xinput1_3.dll", "xinput1_4.dll", "xinput9_1_0.dll",  // Xbox controller
            "dinput8.dll", "dinput.dll",                           // DirectInput (game controllers)
        };

        // Game Launchers/Platforms (strong indicator of games)
        private static readonly string[] GamePlatformDLLs =
        {
            // Steam
            "steam_api.dll", "steam_api64.dll",
            
            // GOG Galaxy
            "galaxy.dll", "galaxy64.dll",
            
            // Epic Online Services
            "eossdk-win64-shipping.dll", "eossdk-win32-shipping.dll",
            
            // Ubisoft Connect
            "uplay_r1_loader.dll", "uplay_r1_loader64.dll",
            "uplay_r2_loader.dll", "uplay_r2_loader64.dll",
            
            // EA Origin
            "origin.dll",
            
            // Battle.net
            "battlenet.dll",
        };

        // Graphics API DLLs
        private static readonly string[] GraphicsAPIs =
        {
            // DirectX
            "d3d9.dll",
            "d3d10.dll", "d3d10_1.dll",
            "d3d11.dll",
            "d3d12.dll",
            "dxgi.dll",
            "ddraw.dll",
           
            // OpenGL
            "opengl32.dll",
            "nvoglv32.dll", "nvoglv64.dll",    // NVIDIA OpenGL
            "atioglxx.dll",                     // AMD OpenGL
            "ig4icd32.dll", "ig4icd64.dll",    // Intel OpenGL
           
            // Vulkan
            "vulkan-1.dll",
            "vulkan-1-999-0-0-0.dll"           // Vulkan SDK versions
        };

        // Game Engines (strong indicator of games vs. 3D modeling apps)
        private static readonly string[] GameEngines =
        {
            // Unity Engine
            "unityplayer.dll",
            "mono-2.0-bdwgc.dll",              // Unity Mono runtime
            
            // Unreal Engine
            "unrealengine", "ue4", "ue5",
            
            // LWJGL (Minecraft Java Edition!)
            "lwjgl", "lwjgl3",
            "lwjgl64.dll", "lwjgl32.dll",
            "jinput-dx8.dll", "jinput-raw.dll",
            
            // GameMaker
            "yoyorunner",
            
            // Source Engine (Valve) - Use only specific Source Engine DLLs
            "tier0.dll", "vstdlib.dll", "materialsystem.dll", "studiorender.dll",
            
            // CryEngine
            "cryengine", "crysystem",
            
            // Godot
            "godot",
            
            // RPG Maker
            "rgss", "rpgvxace",
            
            // Construct
            "nw.dll",
            
            // MonoGame/XNA
            "monogame", "microsoft.xna",
            
            // SDL (Simple DirectMedia Layer - used by many indie games)
            "sdl2.dll", "sdl.dll"
        };

        // Anti-cheat systems (strong indicator of multiplayer games)
        // IMPORTANT: Must be SPECIFIC DLL names to avoid false positives
        private static readonly string[] AntiCheatModules =
        {
            // EasyAntiCheat
            "easyanticheat.exe", "eac_launcher.dll", "eaclient.dll", "easyanticheat_x64.dll",
           
            // BattlEye
            "battleye.dll", "beclient.dll", "beservice.exe", "bedaisy.sys",
           
            // Riot Vanguard
            "vgc.sys", "vgk.sys",
           
            // nProtect GameGuard
            "gameguard.des", "npggnt.des", "npgg.sys",
           
            // FACEIT Anti-Cheat
            "faceitservice.exe",
           
            // Denuvo Anti-Cheat
            "denuvo.dll",
           
            // XIGNCODE3 (removed generic "x3" - too many false positives)
            "xigncode.dll", "xigncode.exe",
           
            // PunkBuster
            "pnkbstra.exe", "pnkbstrb.exe",
           
            // Ricochet (Call of Duty)
            "ricochet.sys",
           
            // Arbiter (Escape from Tarkov)
            "battlestate.dll",
           
            // mhyprot (Genshin Impact)
            "mhyprot2.sys", "mhyprot3.sys"
        };

        // Known 3D modeling/CAD/creative apps to exclude (prevents false positives)
        private static readonly string[] ExcludedProcesses =
        {
            // 3D Modeling & Animation
            "blender", "maya", "3dsmax", "cinema4d", "modo",
            "lightwave", "clarisse", "katana", "houdini",
            
            // CAD & Engineering
            "autocad", "solidworks", "catia", "inventor", "fusion360",
            "sketchup", "rhinoceros", "rhino", "revit", "archicad",
            "freecad", "librecad", "onshape",
            
            // 3D Printing & Slicing (like Cura!)
            "cura", "ultimaker", "prusaslicer", "slic3r", "simplify3d",
            "creality", "flashprint", "ideamaker", "repetier",
            
            // Sculpting & Texturing
            "zbrush", "mudbox", "substance", "substancepainter", "substancedesigner",
            "mari", "bodypaint",
            
            // Rendering Engines
            "vray", "corona", "octane", "redshift", "arnold",
            
            // Compositing & VFX
            "nuke", "fusion", "flame", "smoke",
            
            // Video Editing
            "aftereffects", "premiere", "davinci", "resolve",
            "vegas", "finalcut", "avid",
            
            // 2D Graphics
            "photoshop", "gimp", "krita", "affinity", "corel",
            
            // Windows System Processes
            "svchost", "explorer", "dwm", "csrss", "winlogon",
            "services", "lsass", "smss", "wininit", "taskhost",
            "taskhostw", "sihost", "ctfmon", "conhost",
            
            // Windows UI/UWP Apps
            "startmenuexperiencehost", "searchhost", "lockapp",
            "textinputhost", "shellexperiencehost", "applicationframehost",
            "systemsettings", "securityhealthsystray", "windowsinternal.composableshell",
            
            // Browsers (unless you want to detect browser games)
            "chrome", "firefox", "msedge", "opera", "brave",
            "iexplore", "microsoftedge", "microsoftedgecp",
            
            // IDEs & Development Tools
            "devenv", "code", "rider", "pycharm", "intellij",
            "visualstudio", "vscode", "eclipse", "netbeans",
            
            // Office & Productivity
            "winword", "excel", "powerpnt", "outlook",
            "onenote", "teams", "slack", "discord",
            
            // Antivirus & Security
            "avastui", "avgsvc", "mbam", "malwarebytes",
            "defender", "mssense",
            
            // Other Common Apps
            "spotify", "whatsapp", "telegram", "zoom",
            "copilot", "m365copilot", "cortana",
            "fdm", "utorrent", "qbittorrent",
            "nvidia", "radeon", "geforce",
            "edgegameassist", "xboxgamebar", "xboxpcappft", "xboxgamebarspotify"
        };

        public event EventHandler<GameDetectedEventArgs> GameDetected;
        public event EventHandler<GameExitedEventArgs> GameExited;

        /// <summary>
        /// Get a snapshot of all currently detected games (NEW)
        /// </summary>
        public List<DetectedGame> GetActiveGames()
        {
            lock (_lock)
            {
                return _detectedGames.Values.ToList();
            }
        }

        /// <summary>
        /// Get the count of currently detected games (NEW)
        /// </summary>
        public int GetActiveGameCount()
        {
            lock (_lock)
            {
                return _detectedGames.Count;
            }
        }

        /// <summary>
        /// Check if a specific process ID is a detected game (NEW)
        /// </summary>
        public bool IsGameRunning(int processId)
        {
            lock (_lock)
            {
                return _detectedGames.ContainsKey(processId);
            }
        }

        /// <summary>
        /// Get details about a specific detected game (NEW)
        /// </summary>
        public DetectedGame GetGameDetails(int processId)
        {
            lock (_lock)
            {
                return _detectedGames.TryGetValue(processId, out var game) ? game : null;
            }
        }

        /// <summary>
        /// Start monitoring for game processes
        /// </summary>
        public void StartMonitoring()
        {
            if (_etwSession != null || _kernelSession != null)
            {
                throw new InvalidOperationException("Monitoring already started");
            }

            Console.WriteLine("[DEBUG] StartMonitoring called");

            // Start ETW session for frame presentation (requires admin)
            Console.WriteLine("[DEBUG] Starting ETW frame presentation monitoring thread...");
            Task.Run(() => StartETWMonitoring());

            // Start kernel session for process start/stop events (requires admin)
            Console.WriteLine("[DEBUG] Starting kernel process monitoring thread...");
            Task.Run(() => StartKernelMonitoring());

            // Monitor for process exits
            Console.WriteLine("[DEBUG] Starting process exit monitoring thread...");
            Task.Run(() => MonitorProcessExits());

            Console.WriteLine("[DEBUG] All monitoring threads started");
        }

        /// <summary>
        /// ETW monitoring for frame presentation events
        /// </summary>
        private void StartETWMonitoring()
        {
            try
            {
                // Create ETW session with unique name
                _etwSession = new TraceEventSession("GameDetectorETW_" + Guid.NewGuid());

                // Enable DXGI provider for DirectX frame presentation
                // GUID: {CA11C036-0102-4A2D-A6AD-F03CFED5D3C9}
                _etwSession.EnableProvider("Microsoft-Windows-DXGI");

                // Enable D3D9 provider for older DirectX 9 games
                // GUID: {783ACA0A-790E-4D7F-8451-AA850511C6B9}
                _etwSession.EnableProvider("Microsoft-Windows-D3D9");

                // Listen for present events
                _etwSession.Source.Dynamic.All += OnETWEvent;

                Console.WriteLine("ETW monitoring started. Listening for frame presentation events...");

                // Process events (blocking call)
                _etwSession.Source.Process();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("ERROR: Administrator privileges required for ETW monitoring");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ETW Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Kernel ETW monitoring for process start events (NEW)
        /// </summary>
        private void StartKernelMonitoring()
        {
            try
            {
                Console.WriteLine("[DEBUG] Starting kernel monitoring...");

                // Create kernel session - use a simple unique name
                string sessionName = "GameDetectorKernel";

                // Try to stop any existing session with this name first
                try
                {
                    var existingSession = new TraceEventSession(sessionName);
                    existingSession.Stop();
                    existingSession.Dispose();
                    Console.WriteLine("[DEBUG] Stopped existing kernel session");
                }
                catch { }

                _kernelSession = new TraceEventSession(sessionName);
                Console.WriteLine($"[DEBUG] Created kernel session: {sessionName}");

                // Enable process start/stop events
                _kernelSession.EnableKernelProvider(KernelTraceEventParser.Keywords.Process);
                Console.WriteLine("[DEBUG] Enabled kernel process provider");

                var parser = _kernelSession.Source.Kernel;

                // Handle new process starts
                parser.ProcessStart += (data) =>
                {
                    try
                    {
                        Console.WriteLine($"[DEBUG] ProcessStart event: {data.ProcessName} (PID: {data.ProcessID})");
                        OnProcessStart(data);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] ProcessStart handler failed: {ex.Message}");
                    }
                };

                // Handle process stops
                parser.ProcessStop += (data) =>
                {
                    try
                    {
                        Console.WriteLine($"[DEBUG] ProcessStop event: {data.ProcessName} (PID: {data.ProcessID})");
                        OnProcessStop(data);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] ProcessStop handler failed: {ex.Message}");
                    }
                };

                Console.WriteLine("[DEBUG] Kernel event handlers registered");
                Console.WriteLine("Kernel monitoring started. Listening for new processes...");

                // Process events (blocking call)
                _kernelSession.Source.Process();

                Console.WriteLine("[DEBUG] Kernel session ended");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("ERROR: Administrator privileges required for kernel process monitoring");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kernel ETW Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Handle ETW events for frame presentation
        /// </summary>
        private void OnETWEvent(TraceEvent data)
        {
            // Look for Present-related events
            if (data.OpcodeName.Contains("Present") ||
                data.TaskName.Contains("Present"))
            {
                int processId = data.ProcessID;
                string processName = data.ProcessName;

                // Skip system processes
                if (string.IsNullOrEmpty(processName) ||
                    processName.Equals("dwm.exe", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                lock (_lock)
                {
                    if (!_activeGameProcesses.Contains(processId))
                    {
                        // New game detected via frame presentation
                        _activeGameProcesses.Add(processId);
                        OnGameDetectedInternal(processId, processName, "ETW Frame Presentation");
                    }
                }
            }
        }

        /// <summary>
        /// Handle new process start events from kernel ETW (NEW)
        /// </summary>
        private void OnProcessStart(Microsoft.Diagnostics.Tracing.Parsers.Kernel.ProcessTraceData data)
        {
            int processId = data.ProcessID;
            string processName = data.ProcessName;

            // Skip system processes immediately
            if (string.IsNullOrEmpty(processName) ||
                processName.Equals("dwm.exe", StringComparison.OrdinalIgnoreCase) ||
                processName.Equals("conhost.exe", StringComparison.OrdinalIgnoreCase) ||
                processName.Equals("csrss.exe", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[DEBUG] Skipping system process: {processName}");
                return;
            }

            Console.WriteLine($"[DEBUG] New process detected: {processName} (PID: {processId})");

            // Initial delay to let basic DLLs load
            System.Threading.Thread.Sleep(500);

            try
            {
                // Do an initial quick check
                var initialResult = AnalyzeProcess(processId);

                Console.WriteLine($"[DEBUG] Initial analysis for {processName}:");
                Console.WriteLine($"[DEBUG]   Graphics APIs: {initialResult.GraphicsAPIs.Count}");
                Console.WriteLine($"[DEBUG]   Game Engines: {initialResult.GameEngines.Count}");
                Console.WriteLine($"[DEBUG]   Platforms: {initialResult.GamePlatformDLLs.Count}");
                Console.WriteLine($"[DEBUG]   Input: {initialResult.GameInputDLLs.Count}");
                Console.WriteLine($"[DEBUG]   Anti-Cheat: {initialResult.AntiCheatSystems.Count}");

                // Check if we have gaming-specific indicators but no graphics APIs yet
                // This means graphics DLLs are still loading - we should retry!
                bool hasGamingIndicators = initialResult.GameEngines.Any() ||
                                          initialResult.GamePlatformDLLs.Any() ||
                                          initialResult.GameInputDLLs.Any() ||
                                          initialResult.AntiCheatSystems.Any();

                bool hasGraphicsAPIs = initialResult.GraphicsAPIs.Any();

                // Also check for known slow-loading process types
                bool isSlowLoadingType = processName.ToLower().Contains("java") ||
                                        processName.ToLower().Contains("dotnet") ||
                                        processName.ToLower().Contains("mono");

                if (hasGamingIndicators && !hasGraphicsAPIs)
                {
                    // We found game controller input / Steam API / etc. but no graphics yet
                    // This is almost certainly a game that's still loading - RETRY!
                    Console.WriteLine($"[DEBUG] Found gaming indicators ({GetIndicatorSummary(initialResult)}) but NO graphics APIs - will retry (graphics DLLs still loading)");
                    Console.WriteLine($"[DEBUG] Will check every few seconds for up to 60 seconds...");
                    AnalyzeProcessWithRetry(processId, processName, alreadyWaited: 500);
                }
                else if (isSlowLoadingType && !hasGraphicsAPIs)
                {
                    // Slow-loading runtime (Java, .NET, Mono) with no graphics yet - RETRY
                    Console.WriteLine($"[DEBUG] Slow-loading process type with no graphics APIs - will retry");
                    Console.WriteLine($"[DEBUG] Will check every few seconds for up to 60 seconds...");
                    AnalyzeProcessWithRetry(processId, processName, alreadyWaited: 500);
                }
                else if (hasGraphicsAPIs)
                {
                    // Graphics APIs loaded, we can make a final determination
                    Console.WriteLine($"[DEBUG] Graphics APIs loaded, making final determination");

                    if (initialResult.IsGame)
                    {
                        ReportGameDetected(initialResult, processId);
                    }
                    else
                    {
                        Console.WriteLine($"[DEBUG] Not a game: {processName} - {string.Join(", ", initialResult.DetectionReasons)}");
                    }
                }
                else
                {
                    // No gaming indicators and no graphics APIs - probably not a game
                    Console.WriteLine($"[DEBUG] Not a game: {processName} - {string.Join(", ", initialResult.DetectionReasons)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to analyze process {processName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Get a summary of detected gaming indicators for logging (NEW)
        /// </summary>
        private string GetIndicatorSummary(GameAnalysisResult result)
        {
            var indicators = new List<string>();
            if (result.GameEngines.Any()) indicators.Add("engine");
            if (result.GamePlatformDLLs.Any()) indicators.Add("platform");
            if (result.GameInputDLLs.Any()) indicators.Add("controller");
            if (result.AntiCheatSystems.Any()) indicators.Add("anti-cheat");
            return string.Join(", ", indicators);
        }

        /// <summary>
        /// Analyze a process with retry logic for slow-loading processes (NEW)
        /// Will retry for up to 60 seconds waiting for graphics APIs to load
        /// </summary>
        private void AnalyzeProcessWithRetry(int processId, string processName, int alreadyWaited = 0)
        {
            // Extended retry for games that take a long time to load (up to 60 seconds)
            // Progressive delays: check more frequently at first, then less frequently
            int[] additionalDelays = {
                500,   // 1.0s total
                1000,  // 2.0s total
                2000,  // 4.0s total
                3000,  // 7.0s total
                3000,  // 10.0s total
                5000,  // 15.0s total
                5000,  // 20.0s total
                5000,  // 25.0s total
                5000,  // 30.0s total
                10000, // 40.0s total
                10000, // 50.0s total
                10000  // 60.0s total
            };

            int totalWaited = alreadyWaited;

            for (int attempt = 0; attempt < additionalDelays.Length; attempt++)
            {
                // Wait for the next interval
                int waitTime = additionalDelays[attempt];
                System.Threading.Thread.Sleep(waitTime);
                totalWaited += waitTime;

                try
                {
                    var result = AnalyzeProcess(processId);

                    // Show progress every few seconds so user knows we're still checking
                    if (attempt == 0 || attempt == 2 || attempt == 5 || attempt == 8 || attempt == 11)
                    {
                        Console.WriteLine($"[DEBUG] Still loading... waited {totalWaited / 1000}s for {processName} (checking for graphics APIs)");
                    }

                    Console.WriteLine($"[DEBUG] Retry attempt {attempt + 1}/{additionalDelays.Length} for {processName} (waited {totalWaited}ms total):");
                    Console.WriteLine($"[DEBUG]   Graphics APIs: {result.GraphicsAPIs.Count}");
                    Console.WriteLine($"[DEBUG]   Gaming indicators: {GetIndicatorSummary(result)}");

                    // If we found graphics APIs, we can make a determination
                    if (result.GraphicsAPIs.Any())
                    {
                        Console.WriteLine($"[DEBUG] Graphics APIs loaded after {totalWaited / 1000}s! Making final determination");

                        if (result.IsGame)
                        {
                            ReportGameDetected(result, processId);
                        }
                        else
                        {
                            Console.WriteLine($"[DEBUG] Not a game: {processName} - {string.Join(", ", result.DetectionReasons)}");
                        }
                        return; // Done - we made a determination
                    }
                }
                catch (ArgumentException)
                {
                    // Process exited
                    Console.WriteLine($"[DEBUG] Process {processName} exited before graphics APIs loaded (waited {totalWaited / 1000}s)");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Retry attempt {attempt + 1} failed for {processName}: {ex.Message}");
                    // Don't give up - keep trying
                }
            }

            Console.WriteLine($"[DEBUG] Gave up on {processName} after {totalWaited / 1000}s (no graphics APIs detected - may not be a game or still loading)");
        }

        /// <summary>
        /// Report a detected game with full details (NEW)
        /// </summary>
        private void ReportGameDetected(GameAnalysisResult result, int processId)
        {
            Console.WriteLine($"\n🎮 NEW GAME LAUNCHED: {result.ProcessName} (PID: {processId})");
            Console.WriteLine($"   Score: {result.Score} ({result.Confidence})");
            Console.WriteLine($"   Graphics APIs: {string.Join(", ", result.GraphicsAPIs)}");

            if (result.GameEngines.Any())
            {
                Console.WriteLine($"   Game Engines: {string.Join(", ", result.GameEngines)}");
            }

            if (result.GamePlatformDLLs.Any())
            {
                Console.WriteLine($"   Platforms: {string.Join(", ", result.GamePlatformDLLs)}");
            }

            if (result.GameInputDLLs.Any())
            {
                Console.WriteLine($"   Controller Input: {string.Join(", ", result.GameInputDLLs)}");
            }

            if (result.AntiCheatSystems.Any())
            {
                Console.WriteLine($"   Anti-Cheat: {string.Join(", ", result.AntiCheatSystems)}");
            }

            Console.WriteLine($"   Detection Reasons: {string.Join(", ", result.DetectionReasons)}");
            Console.WriteLine();

            // Add to tracked games list (NEW)
            lock (_lock)
            {
                var detectedGame = new DetectedGame
                {
                    ProcessId = processId,
                    ProcessName = result.ProcessName,
                    DetectedAt = DateTime.Now,
                    Score = result.Score,
                    Confidence = result.Confidence,
                    GraphicsAPIs = result.GraphicsAPIs.ToList(),
                    GameEngines = result.GameEngines.ToList(),
                    GamePlatformDLLs = result.GamePlatformDLLs.ToList(),
                    GameInputDLLs = result.GameInputDLLs.ToList(),
                    AntiCheatSystems = result.AntiCheatSystems.ToList()
                };

                _detectedGames[processId] = detectedGame;
                _activeGameProcesses.Add(processId);
            }

            // Fire the GameDetected event
            OnGameDetectedInternal(processId, result.ProcessName, "New Process Launch");
        }

        /// <summary>
        /// Handle process stop events from kernel ETW (NEW)
        /// </summary>
        private void OnProcessStop(Microsoft.Diagnostics.Tracing.Parsers.Kernel.ProcessTraceData data)
        {
            int processId = data.ProcessID;

            Console.WriteLine($"[DEBUG] ProcessStop: {data.ProcessName} (PID: {processId})");

            lock (_lock)
            {
                if (_activeGameProcesses.Contains(processId))
                {
                    _activeGameProcesses.Remove(processId);

                    // Get game info before removing (NEW)
                    DetectedGame gameInfo = null;
                    if (_detectedGames.TryGetValue(processId, out gameInfo))
                    {
                        _detectedGames.Remove(processId);

                        // Calculate playtime
                        var playtime = DateTime.Now - gameInfo.DetectedAt;

                        Console.WriteLine($"\n❌ Game exited: {data.ProcessName} (PID: {processId})");
                        Console.WriteLine($"   Playtime: {FormatPlaytime(playtime)}");
                    }
                    else
                    {
                        Console.WriteLine($"\n❌ Game exited: {data.ProcessName} (PID: {processId})");
                    }

                    GameExited?.Invoke(this, new GameExitedEventArgs { ProcessId = processId });
                }
            }
        }

        /// <summary>
        /// Format playtime in a readable format (NEW)
        /// </summary>
        private string FormatPlaytime(TimeSpan playtime)
        {
            if (playtime.TotalHours >= 1)
                return $"{(int)playtime.TotalHours}h {playtime.Minutes}m";
            else if (playtime.TotalMinutes >= 1)
                return $"{(int)playtime.TotalMinutes}m {playtime.Seconds}s";
            else
                return $"{playtime.Seconds}s";
        }

        /// <summary>
        /// Analyze a process to determine if it's a game
        /// </summary>
        public GameAnalysisResult AnalyzeProcess(int processId)
        {
            try
            {
                var process = Process.GetProcessById(processId);
                return AnalyzeProcess(process);
            }
            catch (Exception ex)
            {
                return new GameAnalysisResult
                {
                    IsGame = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Analyze a process to determine if it's a game
        /// </summary>
        public GameAnalysisResult AnalyzeProcess(Process process)
        {
            var result = new GameAnalysisResult
            {
                ProcessId = process.Id,
                ProcessName = process.ProcessName
            };

            try
            {
                // Check for Graphics API DLLs
                var graphicsAPIs = GetLoadedGraphicsAPIs(process);
                result.GraphicsAPIs.AddRange(graphicsAPIs);

                if (graphicsAPIs.Any())
                {
                    result.Score += 10;  // REDUCED from 35 - graphics APIs are too common
                    result.DetectionReasons.Add($"Graphics API loaded: {string.Join(", ", graphicsAPIs)}");
                }

                // Check for Game Engines (STRONG indicator - games use these, modeling software doesn't)
                var gameEngines = GetLoadedGameEngines(process);
                result.GameEngines.AddRange(gameEngines);

                if (gameEngines.Any())
                {
                    result.Score += 50;  // INCREASED from 40 - very strong indicator
                    result.DetectionReasons.Add($"Game engine detected: {string.Join(", ", gameEngines)}");
                }

                // Check for Game Controller Input (STRONG indicator - modeling software never uses controllers)
                var gameInputs = GetLoadedGameInputDLLs(process);
                result.GameInputDLLs.AddRange(gameInputs);

                if (gameInputs.Any())
                {
                    result.Score += 40;  // NEW - very strong indicator
                    result.DetectionReasons.Add($"Game controller input detected: {string.Join(", ", gameInputs)}");
                }

                // Check for Game Platform DLLs (VERY STRONG indicator - only games use Steam/Epic/etc.)
                var gamePlatforms = GetLoadedGamePlatformDLLs(process);
                result.GamePlatformDLLs.AddRange(gamePlatforms);

                if (gamePlatforms.Any())
                {
                    result.Score += 60;  // NEW - extremely strong indicator
                    result.DetectionReasons.Add($"Game platform detected: {string.Join(", ", gamePlatforms)}");
                }

                // Check for Anti-Cheat systems (VERY STRONG indicator)
                var antiCheats = GetLoadedAntiCheats(process);
                result.AntiCheatSystems.AddRange(antiCheats);

                if (antiCheats.Any())
                {
                    result.Score += 60;  // INCREASED from 45 - very strong indicator
                    result.DetectionReasons.Add($"Anti-cheat detected: {string.Join(", ", antiCheats)}");
                }

                // Check if actively presenting frames (ETW detection)
                lock (_lock)
                {
                    if (_activeGameProcesses.Contains(process.Id))
                    {
                        result.Score += 30;  // REDUCED from 50 - 3D modeling also presents frames
                        result.DetectionReasons.Add("Actively presenting frames (ETW)");
                    }
                }

                // STRICT DETECTION LOGIC: Require gaming-specific evidence
                // Graphics APIs alone are NOT enough (modeling software uses them too)

                bool hasGameEngine = gameEngines.Any();
                bool hasGameInput = gameInputs.Any();
                bool hasGamePlatform = gamePlatforms.Any();
                bool hasAntiCheat = antiCheats.Any();
                bool hasETW = false;
                lock (_lock)
                {
                    hasETW = _activeGameProcesses.Contains(process.Id);
                }

                // Count gaming-specific indicators (exclude Graphics API and ETW as they're common)
                int gameSpecificIndicators = 0;
                if (hasGameEngine) gameSpecificIndicators++;
                if (hasGameInput) gameSpecificIndicators++;
                if (hasGamePlatform) gameSpecificIndicators++;
                if (hasAntiCheat) gameSpecificIndicators++;

                // ABSOLUTE RULE #1: Games MUST have graphics APIs
                // If no graphics API is loaded, it's definitely not a game
                if (!graphicsAPIs.Any())
                {
                    result.IsGame = false;
                    result.Confidence = "Not a Game";
                    result.DetectionReasons.Add("No graphics API detected - cannot be a game");
                    return result;
                }

                // ABSOLUTE RULE #2: If NO gaming-specific indicators exist, it's NOT A GAME
                // This is the critical filter that eliminates all false positives
                // Gaming-specific = Game Engine, Game Input, Game Platform, or Anti-Cheat
                // Graphics APIs and ETW are NOT gaming-specific (used by modeling software too)

                if (gameSpecificIndicators == 0)
                {
                    // NO gaming-specific evidence whatsoever
                    // Could be: 3D modeling software, Windows UI, browser, video editor, etc.
                    result.IsGame = false;
                    result.Confidence = "Not a Game";

                    if (graphicsAPIs.Any() || hasETW)
                    {
                        result.DetectionReasons.Add($"Graphics/rendering detected but ZERO gaming-specific indicators (no game engine, controller input, game platform, or anti-cheat) - NOT A GAME");
                    }

                    return result;  // Exit immediately - no further checks needed
                }

                // If we get here, we have at least 1 gaming-specific indicator
                // Now use score thresholds

                if (gameSpecificIndicators >= 2)
                {
                    // Multiple gaming-specific indicators - very high confidence
                    result.IsGame = result.Score >= 60;
                    result.Confidence = result.Score >= 100 ? "Very High" : "High";
                }
                else if (gameSpecificIndicators == 1)
                {
                    // Single gaming-specific indicator - proceed with caution
                    // Require minimum score threshold
                    result.IsGame = result.Score >= 60;
                    result.Confidence = result.Score >= 80 ? "High" : "Medium";
                }

                if (result.IsGame)
                {
                    result.Confidence = result.Score >= 85 ? "High" :
                                       result.Score >= 70 ? "Medium" : "Low";
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Get loaded graphics API DLLs from a process
        /// </summary>
        private List<string> GetLoadedGraphicsAPIs(Process process)
        {
            var foundAPIs = new List<string>();

            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    string moduleName = module.ModuleName.ToLower();

                    foreach (var api in GraphicsAPIs)
                    {
                        if (moduleName.Contains(api.ToLower().Replace(".dll", "")))
                        {
                            foundAPIs.Add(api);
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Access denied or process exited - could be 32-bit/64-bit mismatch
                // Try alternative method for Java processes
                if (process.ProcessName.ToLower().Contains("java"))
                {
                    // For Java processes (like Minecraft), assume OpenGL
                    // This is a fallback since we can't always enumerate modules
                    foundAPIs.Add("opengl32.dll (assumed for Java process)");
                }
            }

            return foundAPIs.Distinct().ToList();
        }

        /// <summary>
        /// Get loaded game engine DLLs from a process (NEW)
        /// </summary>
        private List<string> GetLoadedGameEngines(Process process)
        {
            var foundEngines = new List<string>();

            try
            {
                // Check process name first for special cases
                string processNameLower = process.ProcessName.ToLower();

                // Minecraft detection
                if (processNameLower.Contains("minecraft") ||
                    processNameLower.Contains("javaw") ||
                    processNameLower.Contains("java"))
                {
                    // Check if it's actually Minecraft by looking for LWJGL or game-specific patterns
                    try
                    {
                        foreach (ProcessModule module in process.Modules)
                        {
                            string moduleName = module.ModuleName.ToLower();
                            if (moduleName.Contains("lwjgl") || moduleName.Contains("jinput"))
                            {
                                foundEngines.Add("LWJGL (Minecraft Java Edition)");
                                break;
                            }
                        }

                        // If we found LWJGL modules, we're done
                        if (foundEngines.Any())
                            return foundEngines;
                    }
                    catch
                    {
                        // If we can't read modules but process is named minecraft/java
                        // and we detected graphics APIs, assume it's Minecraft
                        if (processNameLower.Contains("minecraft"))
                        {
                            foundEngines.Add("Minecraft (by process name)");
                            return foundEngines;
                        }
                    }
                }

                // Standard engine detection
                foreach (ProcessModule module in process.Modules)
                {
                    string moduleName = module.ModuleName.ToLower();

                    foreach (var engine in GameEngines)
                    {
                        if (moduleName.Contains(engine.ToLower()))
                        {
                            foundEngines.Add(engine);
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Access denied or process exited
            }

            return foundEngines.Distinct().ToList();
        }

        /// <summary>
        /// Get loaded game input DLLs from a process (NEW)
        /// </summary>
        private List<string> GetLoadedGameInputDLLs(Process process)
        {
            var foundInputs = new List<string>();

            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    string moduleName = module.ModuleName.ToLower();

                    foreach (var input in GameInputDLLs)
                    {
                        if (moduleName.Equals(input.ToLower()))
                        {
                            foundInputs.Add(input);
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Access denied or process exited
            }

            return foundInputs.Distinct().ToList();
        }

        /// <summary>
        /// Get loaded game platform DLLs from a process (NEW)
        /// </summary>
        private List<string> GetLoadedGamePlatformDLLs(Process process)
        {
            var foundPlatforms = new List<string>();

            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    string moduleName = module.ModuleName.ToLower();

                    foreach (var platform in GamePlatformDLLs)
                    {
                        string platformLower = platform.ToLower();

                        // EXACT match for platform DLLs
                        if (moduleName.Equals(platformLower))
                        {
                            foundPlatforms.Add(platform);
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Access denied or process exited
            }

            return foundPlatforms.Distinct().ToList();
        }

        /// <summary>
        /// Get loaded anti-cheat modules from a process
        /// </summary>
        private List<string> GetLoadedAntiCheats(Process process)
        {
            var foundAntiCheats = new List<string>();

            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    string moduleName = module.ModuleName.ToLower();

                    foreach (var antiCheat in AntiCheatModules)
                    {
                        string antiCheatLower = antiCheat.ToLower();

                        // EXACT match for anti-cheat DLLs (prevents false positives like "x3" matching random DLLs)
                        if (moduleName.Equals(antiCheatLower))
                        {
                            foundAntiCheats.Add(antiCheat);
                            break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Access denied or process exited
            }

            return foundAntiCheats.Distinct().ToList();
        }

        /// <summary>
        /// Monitor for process exits
        /// </summary>
        private void MonitorProcessExits()
        {
            while (_etwSession != null)
            {
                try
                {
                    lock (_lock)
                    {
                        var exitedProcesses = _activeGameProcesses
                            .Where(pid => !IsProcessRunning(pid))
                            .ToList();

                        foreach (var pid in exitedProcesses)
                        {
                            _activeGameProcesses.Remove(pid);
                            GameExited?.Invoke(this, new GameExitedEventArgs { ProcessId = pid });
                        }
                    }

                    Task.Delay(2000).Wait();
                }
                catch { }
            }
        }

        private bool IsProcessRunning(int processId)
        {
            try
            {
                Process.GetProcessById(processId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void OnGameDetectedInternal(int processId, string processName, string detectionMethod)
        {
            GameDetected?.Invoke(this, new GameDetectedEventArgs
            {
                ProcessId = processId,
                ProcessName = processName,
                DetectionMethod = detectionMethod
            });
        }

        public void Dispose()
        {
            _etwSession?.Dispose();
            _etwSession = null;

            _kernelSession?.Dispose();
            _kernelSession = null;
        }
    }

    // Supporting classes

    /// <summary>
    /// Represents a detected game with full details (NEW)
    /// </summary>
    public class DetectedGame
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public DateTime DetectedAt { get; set; }
        public int Score { get; set; }
        public string Confidence { get; set; }
        public List<string> GraphicsAPIs { get; set; } = new();
        public List<string> GameEngines { get; set; } = new();
        public List<string> GamePlatformDLLs { get; set; } = new();
        public List<string> GameInputDLLs { get; set; } = new();
        public List<string> AntiCheatSystems { get; set; } = new();

        /// <summary>
        /// Get the current playtime
        /// </summary>
        public TimeSpan GetPlaytime()
        {
            return DateTime.Now - DetectedAt;
        }

        /// <summary>
        /// Check if the process is still running
        /// </summary>
        public bool IsRunning()
        {
            try
            {
                Process.GetProcessById(ProcessId);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class GameAnalysisResult
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public bool IsGame { get; set; }
        public int Score { get; set; }
        public string Confidence { get; set; } = "Low";
        public List<string> DetectionReasons { get; set; } = new();
        public List<string> GraphicsAPIs { get; set; } = new();
        public List<string> GameEngines { get; set; } = new();
        public List<string> GameInputDLLs { get; set; } = new();        // NEW
        public List<string> GamePlatformDLLs { get; set; } = new();     // NEW
        public List<string> AntiCheatSystems { get; set; } = new();
        public string ErrorMessage { get; set; }
    }

    public class GameDetectedEventArgs : EventArgs
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string DetectionMethod { get; set; }
    }

    public class GameExitedEventArgs : EventArgs
    {
        public int ProcessId { get; set; }
    }
    // Example usage
    class GamesManager
    {
        private static Stopwatch stopwatch = new Stopwatch();
        public static void GameDetectionUpdater()
        {
            using (var detector = new GameDetector())
            {
                // Subscribe to events
                detector.GameDetected += (s, e) =>
                {
                    if (!stopwatch.IsRunning)
                        stopwatch.Start();
                    Console.WriteLine($"🎮 GAME DETECTED: {e.ProcessName} (PID: {e.ProcessId})");
                    Console.WriteLine($"   Method: {e.DetectionMethod}");

                    // Get detailed analysis
                    var analysis = detector.AnalyzeProcess(e.ProcessId);
                    Console.WriteLine($"   Score: {analysis.Score} ({analysis.Confidence} confidence)");
                    Console.WriteLine($"   Reasons: {string.Join(", ", analysis.DetectionReasons)}");
                    if (analysis.GameEngines.Any())
                    {
                        Console.WriteLine($"   Engines: {string.Join(", ", analysis.GameEngines)}");
                    }
                    if (analysis.GamePlatformDLLs.Any())
                    {
                        Console.WriteLine($"   Platforms: {string.Join(", ", analysis.GamePlatformDLLs)}");
                    }
                    if (analysis.GameInputDLLs.Any())
                    {
                        Console.WriteLine($"   Input: {string.Join(", ", analysis.GameInputDLLs)}");
                    }
                };

                detector.GameExited += (s, e) =>
                {
                    if (stopwatch.IsRunning && detector.GetActiveGameCount() == 0)
                    {
                        stopwatch.Stop();
                        Console.WriteLine($"   Total Monitoring Time: {stopwatch.Elapsed.TotalSeconds} seconds");
                    }
                    Console.WriteLine($"❌ Game exited (PID: {e.ProcessId})");
                };

                Console.WriteLine("Starting game detection...");
                Console.WriteLine("NOTE: Requires Administrator privileges for ETW monitoring");
                Console.WriteLine();

                // Start real-time monitoring (ETW frame presentation + kernel process monitoring)
                detector.StartMonitoring();

                Console.WriteLine("========================================");
                Console.WriteLine("✓ Real-time monitoring is now ACTIVE");
                Console.WriteLine("  - Watching for NEW game launches");
                Console.WriteLine("  - Tracking game exits");
                Console.WriteLine("Press Enter to stop monitoring...");
                Console.WriteLine("========================================\n");

                // Start a background thread to periodically display active games (NEW)
                var displayTask = Task.Run(() =>
                {
                    while (true)
                    {
                        System.Threading.Thread.Sleep(5000); // Every 5 seconds

                        var activeGames = detector.GetActiveGames();
                        if (activeGames.Any())
                        {
                            Console.WriteLine($"\n--- ACTIVE GAMES ({activeGames.Count}) ---");
                            Console.WriteLine(stopwatch.Elapsed.TotalSeconds);
                            foreach (var game in activeGames)
                            {
                                Console.WriteLine($"  • {game.ProcessName} (PID: {game.ProcessId}) - Playtime: {FormatPlaytime(game.GetPlaytime())}");
                            }
                            Console.WriteLine("----------------------------\n");

                        }
                    }
                });

                while (true) { 
                    Thread.Sleep(1000);
                }
            }
        }

        static string FormatPlaytime(TimeSpan playtime)
        {
            if (playtime.TotalHours >= 1)
                return $"{(int)playtime.TotalHours}h {playtime.Minutes}m";
            else if (playtime.TotalMinutes >= 1)
                return $"{(int)playtime.TotalMinutes}m {playtime.Seconds}s";
            else
                return $"{playtime.Seconds}s";
        }
    }
}