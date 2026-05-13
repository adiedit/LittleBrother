using Crypto;
using Network;
using Serialize_Protobuf_Management;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Client
{
    public partial class AgentDetailForm : Form
    {
        private readonly Net _net;
        private readonly string _username;
        private readonly string _agentId;
        private readonly string _computerName;
        private readonly string _agentVersion;
        private readonly string _agentOS;
        private readonly string _agentIP;
        private readonly string _agentStatus;
        private readonly string _agentLastSeen;
        private readonly string _agentUserOnMachine;

        private GroupBox _activeGB;
        private readonly Dictionary<int, byte[]> _screenshotCache = new();

        // ── Rule hits panel (injected into Overview in code) ──────────────────
        private ListView _rvListView = null!;
        private readonly HashSet<string> _dismissedConditions = new(StringComparer.OrdinalIgnoreCase);

        private readonly HashSet<string> _ignoredProcesses = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _ignoredDomains = new(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, int> _lastDomainCount = new();
        private readonly List<ListViewItem> _allHistoryItems = new();

        // ── Rules: Edit button (added in code, no designer change needed) ─────
        private readonly Button _btnEditRule;

        // ── Overview auto-refresh timer ───────────────────────────────────────
        private System.Windows.Forms.Timer _overviewTimer = null!;

        // ── Serialise all network calls — _net is not thread-safe ────────────
        private readonly object _netLock = new object();

        // ── Prevents overview timer firing while a section is loading ─────────
        private volatile bool _isLoading = false;

        private static readonly HashSet<string> SystemProcesses = new(StringComparer.OrdinalIgnoreCase)
        {
            // ── Kernel & pseudo-processes ──────────────────────────────────────
            "System","Idle","System Idle Process","Registry","Secure System",
            "Memory Compression","Interrupts","DPC",

            // ── Session & boot infrastructure ─────────────────────────────────
            "smss","csrss","wininit","winlogon","services","lsass","lsaiso",
            "fontdrvhost","dwm",

            // ── Service host & COM infrastructure ─────────────────────────────
            "svchost","dllhost","conhost","rundll32","msiexec","WmiPrvSE",
            "WmiApSrv","wsmprovhost","wmiprvse",

            // ── Shell & Explorer infrastructure ───────────────────────────────
            "explorer","sihost","ShellExperienceHost","StartMenuExperienceHost",
            "SearchHost","SearchApp","SearchUI","LockApp","TextInputHost",
            "ApplicationFrameHost","RuntimeBroker","backgroundTaskHost",
            "UserOOBEBroker","PhoneExperienceHost","SystemSettings",
            "SettingSyncHost","PresentationFontCache","TabTip","TabTip32",
            "ctfmon","prevhost","smartscreen",

            // ── Task scheduler & background activation ────────────────────────
            "taskhost","taskhostw","taskeng","MusNotification","MusNotifyIcon",
            "CompPkgSrv","wbengine","SystemSettingsBroker",

            // ── Auth & credential ─────────────────────────────────────────────
            "LogonUI","consent","credentialEnrollmentManager","VaultSvc",
            "TokenBroker","lsm",

            // ── Security & antimalware ────────────────────────────────────────
            "MsMpEng","NisSrv","MpCmdRun","SecurityHealthSystray",
            "SecurityHealthService","SgrmBroker","SgrmAgent","WdBoot",
            "WdFilter","MpDefenderCoreService",

            // ── Print & spooler ───────────────────────────────────────────────
            "spoolsv","PrintIsolationHost","PrintWorkflowService","fxssvc",

            // ── Audio ─────────────────────────────────────────────────────────
            "audiodg","AudioSrv",

            // ── Search & indexing ─────────────────────────────────────────────
            "SearchIndexer","SearchProtocolHost","SearchFilterHost",

            // ── Network & connectivity ────────────────────────────────────────
            "sppsvc","sppextcomobj","netprofm","NlaSvc","iphlpsvc","BFE",
            "dot3svc","WlanSvc",

            // ── Windows Update & servicing ────────────────────────────────────
            "TrustedInstaller","tiworker","wuauclt","UsoClient","WaasMedicAgent",
            "WindowsUpdateElevatedInstaller","MicrosoftEdgeUpdate","edgeupdate",
            "EdgeUpdater","usoclient",

            // ── App store & UWP ───────────────────────────────────────────────
            "wsappx","StoreSvc","InstallService","WinStore.App",

            // ── Error reporting & diagnostics ─────────────────────────────────
            "WerFault","WerFaultSecure","wermgr","WerSvc","DiagTrack",
            "CompatTelRunner","PcaSvc","DeviceCensus","DismHost","dismhost",

            // ── COM+ / DTC ────────────────────────────────────────────────────
            "msdtc","dcomlaunch",

            // ── .NET runtime ──────────────────────────────────────────────────
            "mscorsvw","ngen","ngentask","clrjit",

            // ── Miscellaneous Windows built-in ────────────────────────────────
            "dasHost","WUDFHost","PktMon","HxTsr","EoAExperiences","alg","wbem",

            // ── GPU / Display drivers ─────────────────────────────────────────
            "nvcontainer","NVDisplay.Container","nvsphelper64","nvtelemetry",
            "nvwmi","NvNodeServer","NvOAWrapperCache","NvBackend","nvSCPAPISvr",
            "nvxdsync","atieclxx","atiesrxx","amdow","amdfendrsr",
            "AMDRyzenMasterSDK","ccc","ccc2","igfxCUIService","igfxEM","igfxHK",
            "igfxTray","IntelCpHeciSvc",

            // ── Hardware / OEM drivers ────────────────────────────────────────
            "ibtsiva","IntelAudioService","RtkAudUService64","RtkNGUI64",
            "RTKAUDIOSERVICE","SynTPEnh","SynTPHelper","HidService","hidserv",
            "TabletInputService","WTabletServiceCon","WTabletServicePro",

            // ── Virtualisation / Hyper-V ──────────────────────────────────────
            "vmms","vmwp","vmcompute","HvHost","VmAgent","vmtoolsd",
            "vmwaretray","vmwareuser","vmmem",

            // ── Bluetooth & wireless ──────────────────────────────────────────
            "BtvStack","BTAGService","bthserv","BthHFEnum",
        };

        public AgentDetailForm(Net net, string username, string agentId, string computerName,
            string agentVersion = "", string agentOS = "", string agentIP = "",
            string agentStatus = "", string agentLastSeen = "", string agentUserOnMachine = "")
        {
            _net = net;
            _username = username;
            _agentId = agentId;
            _computerName = computerName;
            _agentVersion = agentVersion;
            _agentOS = agentOS;
            _agentIP = agentIP;
            _agentStatus = agentStatus;
            _agentLastSeen = agentLastSeen;
            _agentUserOnMachine = agentUserOnMachine;

            InitializeComponent();

            _btnEditRule = new Button
            {
                Text = "✏ Edit Rule",
                FlatStyle = FlatStyle.Flat,
                Font = Detail_Ru_Button_Build.Font,
                Size = Detail_Ru_Button_Build.Size,
                BackColor = Color.FromArgb(38, 38, 60),
                ForeColor = Color.White,
                UseVisualStyleBackColor = false,
                Enabled = false,
                Anchor = Detail_Ru_Button_Build.Anchor,
            };
            _btnEditRule.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            _btnEditRule.Click += (s, e) => OpenRuleBuilder(_currentRuleString);
            _btnEditRule.Location = new Point(Detail_Ru_Button_Build.Right + 8, Detail_Ru_Button_Build.Top);
            Detail_Ru_Button_Build.Parent.Controls.Add(_btnEditRule);

            BuildChart();
            PopulateOverview();

            Detail_Label_AgentTitle.Text = computerName;
            Detail_Label_AgentSub.Text = $"ID: {agentId}";

            Detail_Hi_TextBox_Search.KeyDown += Detail_Hi_TextBox_Search_KeyDown;

            WindowState = FormWindowState.Maximized;
            ShowPanel(Detail_GB_Overview, Detail_Button_Nav_Overview);

            // ── Start overview auto-refresh (5 s) — must be assigned BEFORE the
            // background task fires so the task's SafeInvoke callback can never
            // see a null reference even if FetchOutputCounts completes very fast.
            _overviewTimer = new System.Windows.Forms.Timer { Interval = 5_000 };
            _overviewTimer.Tick += (s, e) =>
            {
                if (_activeGB != Detail_GB_Overview) return;
                if (_isLoading) return;
                RefreshOverviewFromServer();
            };
            FormClosed += (s, e) => { _overviewTimer.Stop(); _overviewTimer.Dispose(); };

            // ── Pre-populate nav badges from server counts ────────────────────
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var (counts, hits) = FetchOutputCounts();
                    SafeInvoke(() =>
                    {
                        SetNavBadge(Detail_Button_Nav_Messages, "Messages", counts.GetMessageCount());
                        SetNavBadge(Detail_Button_Nav_Keylogs, "Keylogs", counts.GetKeylogCount());
                        SetNavBadge(Detail_Button_Nav_History, "History", counts.GetHistoryDumpCount());
                        SetNavBadge(Detail_Button_Nav_Processes, "Processes", counts.GetProcessInfoCount());
                        SetNavBadge(Detail_Button_Nav_Screenshots, "Screenshots", counts.GetScreenshotCount());
                        PopulateRuleHits(hits);
                        _overviewTimer.Start();
                    });
                }
                catch { SafeInvoke(() => _overviewTimer?.Start()); }
                finally { _isLoading = false; }
            });
        }

        // ══════════════════════════════════════════════════════════════════════
        // OVERVIEW
        // ══════════════════════════════════════════════════════════════════════
        private void PopulateOverview()
        {
            Detail_Ov_Label_ComputerName_Val.Text = _computerName;
            BuildRuleHitsPanel();
            Detail_Ov_Label_Version_Val.Text = _agentVersion;
            Detail_Ov_Label_AgentID_Val.Text = _agentId;

            bool online = _agentStatus.Equals("Online", StringComparison.OrdinalIgnoreCase);
            Detail_Ov_Label_Status_Val.Text = _agentStatus;
            Detail_Ov_Label_Status_Val.ForeColor = online
                ? Color.FromArgb(34, 197, 94)
                : Color.FromArgb(239, 68, 68);
        }

        private void BuildRuleHitsPanel()
        {
            var div2 = new Panel { BackColor = Color.FromArgb(38, 38, 60), Location = new Point(24, 340), Size = new Size(724, 1) };
            Detail_GB_Overview.Controls.Add(div2);

            var hdr = new Label { Text = "Rule Hits", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(99, 102, 241), Location = new Point(24, 354), AutoSize = true };
            Detail_GB_Overview.Controls.Add(hdr);

            var sub = new Label { Text = "Click a row to open the rule  •  × to dismiss", Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(24, 376), AutoSize = true };
            Detail_GB_Overview.Controls.Add(sub);

            _rvListView = new ListView
            {
                Location = new Point(24, 400),
                Size = new Size(724, 300),
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                BackColor = Color.FromArgb(22, 22, 36),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.None,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                Cursor = Cursors.Hand,
            };
            _rvListView.Columns.Add("Condition", 490);
            _rvListView.Columns.Add("Hits", 130, HorizontalAlignment.Right);
            _rvListView.Columns.Add("", 70, HorizontalAlignment.Center);

            _rvListView.MouseClick += (s, e) =>
            {
                var hit = _rvListView.HitTest(e.Location);
                if (hit.Item == null || hit.Item.Tag == null) return;
                if (hit.Item.SubItems.Count < 3) return;

                string condition = hit.Item.Tag as string ?? "";

                int colX = 0, clickedCol = -1;
                for (int ci = 0; ci < _rvListView.Columns.Count; ci++)
                {
                    colX += _rvListView.Columns[ci].Width;
                    if (e.X < colX) { clickedCol = ci; break; }
                }

                if (clickedCol == 2)
                    DismissRuleHit(condition, hit.Item);
                else
                {
                    ShowPanel(Detail_GB_Rules, Detail_Button_Nav_Rules);
                    LoadRules();
                }
            };

            Detail_GB_Overview.Controls.Add(_rvListView);
        }

        private void DismissRuleHit(string condition, ListViewItem item)
        {
            _dismissedConditions.Add(condition);
            _rvListView.Items.Remove(item);

            if (_rvListView.Items.Count == 0)
            {
                var empty = new ListViewItem("No rule hits recorded yet.");
                empty.SubItems.Add("—"); empty.SubItems.Add("");
                empty.ForeColor = Color.FromArgb(100, 116, 139);
                _rvListView.Items.Add(empty);
            }
        }

        private void PopulateRuleHits(AgentMultipleRuleHitso hits)
        {
            if (_rvListView == null) return;
            _rvListView.Items.Clear();

            var list = hits.GetList();
            if (list.Count == 0)
            {
                var empty = new ListViewItem("No rule hits recorded yet.");
                empty.SubItems.Add("—"); empty.SubItems.Add("");
                empty.ForeColor = Color.FromArgb(100, 116, 139);
                _rvListView.Items.Add(empty);
                return;
            }

            foreach (var h in list)
            {
                if (_dismissedConditions.Contains(h.GetCondition())) continue;

                var item = new ListViewItem(DecodeCondition(h.GetCondition()));
                item.SubItems.Add(h.GetHits().ToString());
                item.SubItems.Add("×");
                item.Tag = h.GetCondition();

                item.ForeColor = h.GetHits() >= 100 ? Color.FromArgb(251, 113, 133) :
                                 h.GetHits() >= 20 ? Color.FromArgb(251, 191, 36) :
                                                      Color.FromArgb(226, 232, 240);
                item.SubItems[2].ForeColor = Color.FromArgb(100, 116, 139);
                _rvListView.Items.Add(item);
            }

            if (_rvListView.Items.Count == 0)
            {
                var empty = new ListViewItem("No rule hits recorded yet.");
                empty.SubItems.Add("—"); empty.SubItems.Add("");
                empty.ForeColor = Color.FromArgb(100, 116, 139);
                _rvListView.Items.Add(empty);
            }
        }

        private void RefreshOverviewFromServer()
        {
            if (_isLoading) return;
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentSingleListInfoo(FetchAgentInfo());
                    bool online = data.IsOnline();
                    string status = online ? "Online" : "Offline";

                    SafeInvoke(() =>
                    {
                        Detail_Ov_Label_Status_Val.Text = status;
                        Detail_Ov_Label_Status_Val.ForeColor = online
                            ? Color.FromArgb(34, 197, 94)
                            : Color.FromArgb(239, 68, 68);

                        Detail_Ov_Label_Status_Val.BackColor = Color.FromArgb(
                            online ? 20 : 40, online ? 34 : 239,
                            online ? 197 : 68, online ? 94 : 68);
                        var pulse = new System.Windows.Forms.Timer { Interval = 300 };
                        pulse.Tick += (s, e) => { Detail_Ov_Label_Status_Val.BackColor = Color.Transparent; pulse.Stop(); pulse.Dispose(); };
                        pulse.Start();
                    });
                }
                catch { /* silently ignore */ }
                finally { _isLoading = false; }
            });
        }

        // ══════════════════════════════════════════════════════════════════════
        // CHART
        // ══════════════════════════════════════════════════════════════════════
        private void BuildChart()
        {
            Detail_Pr_Chart.ChartAreas.Clear();
            Detail_Pr_Chart.Series.Clear();
            Detail_Pr_Chart.Legends.Clear();
            Detail_Pr_Chart.Titles.Clear();
            Detail_Pr_Chart.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Pr_Chart.BorderlineColor = Color.Transparent;
            Detail_Pr_Chart.BorderlineDashStyle = ChartDashStyle.NotSet;

            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.FromArgb(22, 22, 36);
            area.BorderColor = Color.Transparent;
            area.Position = new ElementPosition(0, 0, 100, 100);
            area.InnerPlotPosition = new ElementPosition(9, 3, 87, 60);

            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(148, 163, 184);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            area.AxisX.LabelStyle.Angle = -40;
            area.AxisX.LabelStyle.IsEndLabelVisible = true;
            area.AxisX.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.IsMarginVisible = false;

            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(148, 163, 184);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            area.AxisY.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(38, 38, 60);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisY.MajorTickMark.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisY.Title = "CPU Time (s)";
            area.AxisY.TitleForeColor = Color.FromArgb(100, 116, 139);
            area.AxisY.TitleFont = new Font("Segoe UI", 8F);
            Detail_Pr_Chart.ChartAreas.Add(area);

            Series s = new Series("CPU Time");
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.FromArgb(99, 102, 241);
            s.BorderColor = Color.FromArgb(130, 133, 255);
            s.BorderWidth = 1;
            s.XValueType = ChartValueType.Int32;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.FromArgb(226, 232, 240);
            s.Font = new Font("Segoe UI", 7F);
            s["PointWidth"] = "0.7";
            Detail_Pr_Chart.Series.Add(s);
        }

        private void PopulateChart(List<(string Name, double CpuSec)> data)
        {
            if (Detail_Pr_Chart.Series.Count == 0) BuildChart();
            Series s = Detail_Pr_Chart.Series["CPU Time"];
            s.Points.Clear();

            var filtered = new List<(string Name, double Cpu)>();
            foreach (var item in data)
                if (!SystemProcesses.Contains(item.Name) && !_ignoredProcesses.Contains(item.Name) && item.CpuSec > 0)
                    filtered.Add((item.Name, item.CpuSec));

            filtered.Sort((a, b) => b.Cpu.CompareTo(a.Cpu));
            int take = Math.Min(15, filtered.Count);
            if (take == 0) { Detail_Pr_Chart.Invalidate(); return; }

            var area = Detail_Pr_Chart.ChartAreas["Main"];
            area.AxisX.CustomLabels.Clear();
            double max = 0;

            for (int i = 0; i < take; i++)
            {
                double val = filtered[i].Cpu;
                if (val > max) max = val;
                var pt = new DataPoint();
                pt.XValue = i + 1;
                pt.YValues = new[] { val };
                pt.Color = Color.FromArgb(Math.Max(70, 99 - i * 3), Math.Max(70, 102 - i * 3), 255);
                pt.Label = val >= 60 ? $"{val / 60:F0}m" : $"{val:F0}s";
                s.Points.Add(pt);

                var lbl = new CustomLabel();
                lbl.FromPosition = i + 0.5;
                lbl.ToPosition = i + 1.5;
                lbl.Text = filtered[i].Name;
                lbl.ForeColor = Color.FromArgb(148, 163, 184);
                area.AxisX.CustomLabels.Add(lbl);
            }

            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = take + 0.5;
            area.AxisX.Interval = 1;

            double niceMax = max * 1.25; if (niceMax <= 0) niceMax = 10;
            double rawInterval = niceMax / 5.0;
            double mag = rawInterval > 0 ? Math.Pow(10, Math.Floor(Math.Log10(rawInterval))) : 1;
            double niceInterval = Math.Ceiling(rawInterval / mag) * mag;

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = niceMax;
            area.AxisY.IsStartedFromZero = true;
            area.AxisY.Interval = niceInterval > 0 ? niceInterval : 1;

            int chartWidth = take * 120 + 300;
            Detail_Pr_Chart.Width = chartWidth;
            Detail_Pr_Chart.Size = new Size(chartWidth, Detail_Pr_Chart.Height);
            Detail_Panel_ChartScroll.AutoScroll = true;
            Detail_Panel_ChartScroll.AutoScrollMinSize = new Size(chartWidth, 0);
            Detail_Pr_Chart.Invalidate();
        }

        // ══════════════════════════════════════════════════════════════════════
        // PROCESS IGNORE
        // ══════════════════════════════════════════════════════════════════════
        private void SetupProcessContextMenu()
        {
            var menu = new ContextMenuStrip();
            menu.BackColor = Color.FromArgb(28, 28, 45);
            menu.ForeColor = Color.FromArgb(226, 232, 240);
            menu.Font = new Font("Segoe UI", 9F);
            menu.Renderer = new DarkMenuRenderer();

            var ignoreItem = new ToolStripMenuItem("Ignore process (hide from chart)");
            ignoreItem.ForeColor = Color.FromArgb(251, 113, 133);
            ignoreItem.Click += (s, e) =>
            {
                if (Detail_Pr_ListView.SelectedItems.Count == 0) return;
                string name = Detail_Pr_ListView.SelectedItems[0].Text;
                _ignoredProcesses.Add(name);
                StyleIgnoredRow(Detail_Pr_ListView.SelectedItems[0]);
                RefreshChartFromListView();
            };

            var unignoreItem = new ToolStripMenuItem("Remove ignore");
            unignoreItem.Click += (s, e) =>
            {
                if (Detail_Pr_ListView.SelectedItems.Count == 0) return;
                string name = Detail_Pr_ListView.SelectedItems[0].Text;
                _ignoredProcesses.Remove(name);
                var row = Detail_Pr_ListView.SelectedItems[0];
                row.ForeColor = Color.FromArgb(226, 232, 240);
                foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                    si.ForeColor = Color.FromArgb(226, 232, 240);
                RefreshChartFromListView();
            };

            var clearItem = new ToolStripMenuItem("Clear all ignored");
            clearItem.Click += (s, e) =>
            {
                _ignoredProcesses.Clear();
                foreach (ListViewItem row in Detail_Pr_ListView.Items)
                {
                    row.ForeColor = Color.FromArgb(226, 232, 240);
                    foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                        si.ForeColor = Color.FromArgb(226, 232, 240);
                }
                LoadProcesses();
            };

            menu.Items.Add(ignoreItem);
            menu.Items.Add(unignoreItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(clearItem);

            menu.Opening += (s, e) =>
            {
                bool has = Detail_Pr_ListView.SelectedItems.Count > 0;
                ignoreItem.Enabled = has;
                unignoreItem.Enabled = has && _ignoredProcesses.Contains(Detail_Pr_ListView.SelectedItems[0]?.Text ?? "");
                clearItem.Enabled = _ignoredProcesses.Count > 0;
            };

            Detail_Pr_ListView.ContextMenuStrip = menu;
            foreach (ListViewItem row in Detail_Pr_ListView.Items)
                if (_ignoredProcesses.Contains(row.Text))
                    StyleIgnoredRow(row);
        }

        private void RefreshChartFromListView()
        {
            var chartData = new List<(string Name, double CpuSec)>();
            foreach (ListViewItem row in Detail_Pr_ListView.Items)
                if (double.TryParse(
                    row.SubItems[4].Text.TrimEnd('s', 'm').Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double val))
                    chartData.Add((row.Text, row.SubItems[4].Text.EndsWith("m") ? val * 60 : val));
            PopulateChart(chartData);
        }

        private static void StyleIgnoredRow(ListViewItem row)
        {
            row.ForeColor = Color.FromArgb(75, 75, 95);
            foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                si.ForeColor = Color.FromArgb(75, 75, 95);
        }

        // ══════════════════════════════════════════════════════════════════════
        // NAV
        // ══════════════════════════════════════════════════════════════════════
        private void ShowPanel(GroupBox target, Button activeBtn)
        {
            foreach (GroupBox gb in new[] {
                Detail_GB_Overview, Detail_GB_History, Detail_GB_Keylogs,
                Detail_GB_Screenshots, Detail_GB_Processes, Detail_GB_Rules,
                Detail_GB_Messages })
                gb.Visible = (gb == target);

            _activeGB = target;

            foreach (Button b in new[] {
                Detail_Button_Nav_Overview,  Detail_Button_Nav_History,
                Detail_Button_Nav_Keylogs,   Detail_Button_Nav_Screenshots,
                Detail_Button_Nav_Processes, Detail_Button_Nav_Rules,
                Detail_Button_Nav_Messages })
            {
                bool active = (b == activeBtn);
                b.BackColor = active ? Color.FromArgb(99, 102, 241) : Color.FromArgb(38, 38, 60);
                b.FlatAppearance.BorderColor = b.BackColor;
                b.ForeColor = Color.White;
            }
        }

        private static void SetNavBadge(Button btn, string baseName, int count)
        {
            btn.Text = count > 0 ? $"{baseName} ({count})" : $"{baseName} —";
        }

        private void Detail_Button_Nav_Overview_Click(object s, EventArgs e) => ShowPanel(Detail_GB_Overview, Detail_Button_Nav_Overview);
        private void Detail_Button_Nav_History_Click(object s, EventArgs e) { ShowPanel(Detail_GB_History, Detail_Button_Nav_History); LoadHistory(); }
        private void Detail_Button_Nav_Keylogs_Click(object s, EventArgs e) { ShowPanel(Detail_GB_Keylogs, Detail_Button_Nav_Keylogs); LoadKeylogs(); }
        private void Detail_Button_Nav_Screenshots_Click(object s, EventArgs e) { ShowPanel(Detail_GB_Screenshots, Detail_Button_Nav_Screenshots); LoadScreenshots(); }
        private void Detail_Button_Nav_Processes_Click(object s, EventArgs e) { ShowPanel(Detail_GB_Processes, Detail_Button_Nav_Processes); LoadProcesses(); }
        private void Detail_Button_Nav_Rules_Click(object s, EventArgs e) { ShowPanel(Detail_GB_Rules, Detail_Button_Nav_Rules); LoadRules(); }
        private void Detail_Button_Nav_Messages_Click(object s, EventArgs e) { ShowPanel(Detail_GB_Messages, Detail_Button_Nav_Messages); LoadMessages(); }

        private void Detail_Button_Refresh_Click(object s, EventArgs e)
        {
            if (_activeGB == Detail_GB_History) LoadHistory();
            else if (_activeGB == Detail_GB_Keylogs) LoadKeylogs();
            else if (_activeGB == Detail_GB_Screenshots) LoadScreenshots();
            else if (_activeGB == Detail_GB_Processes) LoadProcesses();
            else if (_activeGB == Detail_GB_Rules) LoadRules();
            else if (_activeGB == Detail_GB_Messages) LoadMessages();
        }

        private void Detail_Button_Back_Click(object s, EventArgs e) => Close();

        // ══════════════════════════════════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════════════════════════════════
        private byte[] FetchHeavy(string dataType)
        {
            lock (_netLock)
            {
                _net.SendEncryptedStringToServer(
                    "GIVE_ALL" + Protocol.Delimiters.Program +
                    _agentId + Protocol.Delimiters.Program + dataType);
                return _net.ReceiveHeavyDecryptedMessageToBytes();
            }
        }

        private byte[] FetchAgentInfo()
        {
            lock (_netLock)
            {
                _net.SendEncryptedStringToServer(
                    "GIVE_AGENT_INFO" + Protocol.Delimiters.Program + _agentId);
                return _net.ReceiveHeavyDecryptedMessageToBytes();
            }
        }

        private (AgentSingleOutputCountero counts, AgentMultipleRuleHitso hits) FetchOutputCounts()
        {
            lock (_netLock)
            {
                _net.SendEncryptedStringToServer(
                    "GIVE_ALL_MESSAGE_COUNTER" + Protocol.Delimiters.Program + _agentId);
                var counts = new AgentSingleOutputCountero(_net.ReceiveHeavyDecryptedMessageToBytes());
                var hits = new AgentMultipleRuleHitso(_net.ReceiveHeavyDecryptedMessageToBytes());
                return (counts, hits);
            }
        }

        private static string[] Fields(string entry) => entry.Split(Protocol.Delimiters.Field);

        private void SafeInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { Invoke(action); }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private static string DecodeCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition)) return condition;
            int eq = condition.IndexOf("== \"");
            if (eq < 0) return condition;
            int start = eq + 4;
            int end = condition.IndexOf('"', start);
            if (end < 0) return condition;
            string token = condition[start..end];
            try
            {
                byte[] decoded = Crypto.Base62.Decode(token).Reverse().ToArray();
                string plain = System.Text.Encoding.UTF8.GetString(decoded);
                return condition[..start] + plain + condition[end..];
            }
            catch { return condition; }
        }

        private static string ExtractWindowName(string keyInterval)
        {
            if (string.IsNullOrEmpty(keyInterval)) return "—";

            int start = keyInterval.IndexOf("[Switched To: ");
            if (start >= 0)
            {
                int end = keyInterval.IndexOf(']', start);
                if (end > start)
                {
                    string name = keyInterval[(start + 14)..end].Trim().TrimStart('*').Trim();
                    if (!string.IsNullOrEmpty(name)) return name;
                }
            }

            start = keyInterval.IndexOf("[Switched To a new Window Called ");
            if (start >= 0)
            {
                int end = keyInterval.IndexOf(']', start);
                if (end > start)
                {
                    string name = keyInterval[(start + 33)..end].Trim().TrimStart('*').Trim();
                    if (!string.IsNullOrEmpty(name)) return name;
                }
            }

            return "—";
        }

        private static void StyleListItem(ListViewItem item, Color fg)
        {
            item.ForeColor = fg;
            foreach (ListViewItem.ListViewSubItem si in item.SubItems)
                si.ForeColor = fg;
        }

        // ══════════════════════════════════════════════════════════════════════
        // HISTORY
        // ══════════════════════════════════════════════════════════════════════
        private void LoadHistory()
        {
            Detail_Hi_ListView.Items.Clear();
            Detail_Hi_Label_Subtitle.Text = "Loading...";
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentMultipleHistoryDumpo(FetchHeavy("HISTORYDUMP"));
                    var list = data.GetList();

                    SafeInvoke(() =>
                    {
                        if (list.Count == 0)
                        {
                            Detail_Hi_Label_Subtitle.Text = "No history recorded.";
                            SetNavBadge(Detail_Button_Nav_History, "History", 0);
                            return;
                        }

                        var domainCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                        foreach (var h in list)
                        {
                            var item = new ListViewItem(h.GetTitle());
                            item.SubItems.Add(h.GetSite());
                            item.SubItems.Add(h.GetTimestampDateTime().ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                            item.SubItems.Add(h.GetBrowser());
                            item.Tag = h.GetCondition();
                            Detail_Hi_ListView.Items.Add(item);

                            string domain = ExtractDomain(h.GetSite());
                            if (!string.IsNullOrEmpty(domain))
                            {
                                domainCount.TryGetValue(domain, out int count);
                                domainCount[domain] = count + 1;
                            }
                        }

                        _allHistoryItems.Clear();
                        foreach (ListViewItem item in Detail_Hi_ListView.Items)
                            _allHistoryItems.Add(item);

                        Detail_Hi_Label_Subtitle.Text = $"{Detail_Hi_ListView.Items.Count} history entries";
                        SetNavBadge(Detail_Button_Nav_History, "History", Detail_Hi_ListView.Items.Count);
                        PopulateHistoryChart(domainCount);
                        SetupHistoryChartContextMenu();
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Hi_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        private void SetupHistoryChartContextMenu()
        {
            var menu = new ContextMenuStrip();
            menu.BackColor = Color.FromArgb(28, 28, 45);
            menu.ForeColor = Color.FromArgb(226, 232, 240);
            menu.Font = new Font("Segoe UI", 9F);
            menu.Renderer = new DarkMenuRenderer();

            var ignoreItem = new ToolStripMenuItem("Ignore domain (hide from chart)");
            ignoreItem.ForeColor = Color.FromArgb(251, 113, 133);
            ignoreItem.Click += (s, e) =>
            {
                if (Detail_Hi_ListView.SelectedItems.Count == 0) return;
                string domain = ExtractDomain(Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text);
                if (string.IsNullOrEmpty(domain)) return;
                _ignoredDomains.Add(domain);
                foreach (ListViewItem row in Detail_Hi_ListView.Items)
                    if (ExtractDomain(row.SubItems[1].Text).Equals(domain, StringComparison.OrdinalIgnoreCase))
                        StyleIgnoredRow(row);
                PopulateHistoryChart(_lastDomainCount);
            };

            var unignoreItem = new ToolStripMenuItem("Remove ignore");
            unignoreItem.Click += (s, e) =>
            {
                if (Detail_Hi_ListView.SelectedItems.Count == 0) return;
                string domain = ExtractDomain(Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text);
                if (string.IsNullOrEmpty(domain)) return;
                _ignoredDomains.Remove(domain);
                foreach (ListViewItem row in Detail_Hi_ListView.Items)
                    if (ExtractDomain(row.SubItems[1].Text).Equals(domain, StringComparison.OrdinalIgnoreCase))
                    {
                        row.ForeColor = Color.FromArgb(226, 232, 240);
                        foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                            si.ForeColor = Color.FromArgb(226, 232, 240);
                    }
                PopulateHistoryChart(_lastDomainCount);
            };

            var clearItem = new ToolStripMenuItem("Clear all ignored domains");
            clearItem.Click += (s, e) =>
            {
                _ignoredDomains.Clear();
                foreach (ListViewItem row in Detail_Hi_ListView.Items)
                {
                    row.ForeColor = Color.FromArgb(226, 232, 240);
                    foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                        si.ForeColor = Color.FromArgb(226, 232, 240);
                }
                PopulateHistoryChart(_lastDomainCount);
            };

            menu.Items.Add(ignoreItem);
            menu.Items.Add(unignoreItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(clearItem);

            menu.Opening += (s, e) =>
            {
                bool has = Detail_Hi_ListView.SelectedItems.Count > 0;
                string dom = has ? ExtractDomain(Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text) : "";
                ignoreItem.Enabled = has && !string.IsNullOrEmpty(dom);
                unignoreItem.Enabled = has && _ignoredDomains.Contains(dom);
                clearItem.Enabled = _ignoredDomains.Count > 0;
            };

            Detail_Hi_ListView.ContextMenuStrip = menu;
            foreach (ListViewItem row in Detail_Hi_ListView.Items)
                if (_ignoredDomains.Contains(ExtractDomain(row.SubItems[1].Text)))
                    StyleIgnoredRow(row);
        }

        private static string ExtractDomain(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            try
            {
                if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    url = "https://" + url;
                string host = new Uri(url).Host.ToLowerInvariant();
                if (host.StartsWith("www.")) host = host[4..];
                return host;
            }
            catch { return ""; }
        }

        private void PopulateHistoryChart(Dictionary<string, int> domainCount)
        {
            Detail_Hi_Chart.ChartAreas.Clear();
            Detail_Hi_Chart.Series.Clear();
            Detail_Hi_Chart.Legends.Clear();
            Detail_Hi_Chart.Titles.Clear();
            if (domainCount.Count == 0) return;
            _lastDomainCount = domainCount;

            var sorted = new List<KeyValuePair<string, int>>();
            foreach (var kv in domainCount)
                if (!_ignoredDomains.Contains(kv.Key))
                    sorted.Add(kv);
            sorted.Sort((a, b) => b.Value.CompareTo(a.Value));
            int take = Math.Min(20, sorted.Count);

            ChartArea area = new ChartArea("HiMain");
            area.BackColor = Color.FromArgb(22, 22, 36);
            area.BorderColor = Color.Transparent;
            area.Position = new ElementPosition(0, 0, 100, 100);
            area.InnerPlotPosition = new ElementPosition(7, 3, 89, 60);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(148, 163, 184);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            area.AxisX.LabelStyle.Angle = -40;
            area.AxisX.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.IsMarginVisible = false;
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(148, 163, 184);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            area.AxisY.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(38, 38, 60);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisY.Title = "Visits";
            area.AxisY.TitleForeColor = Color.FromArgb(100, 116, 139);
            area.AxisY.TitleFont = new Font("Segoe UI", 8F);
            area.AxisY.IsStartedFromZero = true;
            Detail_Hi_Chart.ChartAreas.Add(area);

            Series s = new Series("Visits");
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.FromArgb(99, 102, 241);
            s.BorderColor = Color.FromArgb(130, 133, 255);
            s.BorderWidth = 1;
            s.XValueType = ChartValueType.Int32;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.FromArgb(226, 232, 240);
            s.Font = new Font("Segoe UI", 7F);
            s["PointWidth"] = "0.6";
            Detail_Hi_Chart.Series.Add(s);

            area.AxisX.CustomLabels.Clear();
            int maxVal = 0;
            for (int i = 0; i < take; i++)
            {
                int visits = sorted[i].Value;
                if (visits > maxVal) maxVal = visits;
                var pt = new DataPoint();
                pt.XValue = i + 1;
                pt.YValues = new double[] { visits };
                pt.Color = Color.FromArgb(Math.Max(70, 99 - i * 3), Math.Max(70, 102 - i * 3), 255);
                pt.Label = visits.ToString();
                s.Points.Add(pt);
                var lbl = new CustomLabel();
                lbl.FromPosition = i + 0.5;
                lbl.ToPosition = i + 1.5;
                lbl.Text = sorted[i].Key;
                lbl.ForeColor = Color.FromArgb(148, 163, 184);
                area.AxisX.CustomLabels.Add(lbl);
            }

            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = take + 0.5;
            area.AxisX.Interval = 1;

            double niceMax = maxVal * 1.25;
            double rawInterval = niceMax / 5.0;
            double mag = rawInterval > 0 ? Math.Pow(10, Math.Floor(Math.Log10(rawInterval))) : 1;
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = niceMax > 0 ? niceMax : 10;
            area.AxisY.Interval = Math.Ceiling(rawInterval / mag) * mag;

            int chartWidth = Math.Max(1600, take * 120 + 300);
            Detail_Hi_Chart.Size = new Size(chartWidth, Detail_Hi_Chart.Height);
            Detail_Hi_Panel_ChartScroll.AutoScrollMinSize = new Size(chartWidth, 0);
            Detail_Hi_Chart.Invalidate();
        }

        private void Detail_Hi_Button_Search_Click(object s, EventArgs e)
        {
            string q = Detail_Hi_TextBox_Search.Text.Trim().ToLowerInvariant();
            Detail_Hi_ListView.BeginUpdate();
            Detail_Hi_ListView.Items.Clear();

            if (string.IsNullOrEmpty(q))
            {
                foreach (ListViewItem item in _allHistoryItems)
                    Detail_Hi_ListView.Items.Add(item);
                Detail_Hi_Label_Subtitle.Text = $"{_allHistoryItems.Count} history entries";
            }
            else
            {
                foreach (ListViewItem item in _allHistoryItems)
                {
                    bool match = item.Text.ToLowerInvariant().Contains(q)
                        || (item.SubItems.Count > 1 && item.SubItems[1].Text.ToLowerInvariant().Contains(q))
                        || (item.SubItems.Count > 2 && item.SubItems[2].Text.ToLowerInvariant().Contains(q))
                        || (item.SubItems.Count > 3 && item.SubItems[3].Text.ToLowerInvariant().Contains(q))
                        || (item.Tag is string tag && tag.ToLowerInvariant().Contains(q));
                    if (match) Detail_Hi_ListView.Items.Add(item);
                }
                Detail_Hi_Label_Subtitle.Text = $"{Detail_Hi_ListView.Items.Count} of {_allHistoryItems.Count} entries match \"{q}\"";
            }
            Detail_Hi_ListView.EndUpdate();
        }

        private void Detail_Hi_TextBox_Search_KeyDown(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) Detail_Hi_Button_Search_Click(s, EventArgs.Empty);
            else if (e.KeyCode == Keys.Escape) { Detail_Hi_TextBox_Search.Clear(); Detail_Hi_Button_Search_Click(s, EventArgs.Empty); }
        }

        // ══════════════════════════════════════════════════════════════════════
        // KEYLOGS
        // ══════════════════════════════════════════════════════════════════════
        private void LoadKeylogs()
        {
            Detail_Kl_ListView.Items.Clear();
            Detail_Kl_RichText.Text = "Select a session above to view full keystrokes...";
            Detail_Kl_Label_Subtitle.Text = "Loading...";
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentMultipleKeylogIntervalo(FetchHeavy("KEYLOG"));
                    var list = data.GetList();

                    SafeInvoke(() =>
                    {
                        if (list.Count == 0)
                        {
                            Detail_Kl_Label_Subtitle.Text = "No keylogs recorded.";
                            SetNavBadge(Detail_Button_Nav_Keylogs, "Keylogs", 0);
                            return;
                        }
                        foreach (var k in list)
                        {
                            string full = k.GetKeyInterval();
                            string windowName = ExtractWindowName(full);
                            string preview = full.Length > 80 ? full[..80] + "…" : full;

                            var item = new ListViewItem(windowName);
                            item.SubItems.Add(k.GetTimestampDateTime().ToString());
                            item.SubItems.Add(preview);
                            item.Tag = full;
                            Detail_Kl_ListView.Items.Add(item);
                        }
                        Detail_Kl_Label_Subtitle.Text = $"{Detail_Kl_ListView.Items.Count} sessions — click to expand";
                        SetNavBadge(Detail_Button_Nav_Keylogs, "Keylogs", Detail_Kl_ListView.Items.Count);
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Kl_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        private void Detail_Kl_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Kl_ListView.SelectedItems.Count == 0) return;
            Detail_Kl_RichText.Text = Detail_Kl_ListView.SelectedItems[0].Tag as string ?? "";
        }

        // ══════════════════════════════════════════════════════════════════════
        // SCREENSHOTS
        // ══════════════════════════════════════════════════════════════════════
        private void LoadScreenshots()
        {
            Detail_Sc_ListView.Items.Clear();
            _screenshotCache.Clear();
            Detail_Sc_PictureBox.Image = null;
            Detail_Sc_Button_Save.Enabled = false;
            Detail_Sc_Label_Hint.Text = "Select a screenshot from the list to preview";
            Detail_Sc_Label_Subtitle.Text = "Loading...";
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentMultipleScreenShoto(FetchHeavy("SCREENSHOTS"));
                    var entries = data.GetList();

                    SafeInvoke(() =>
                    {
                        if (entries.Count == 0)
                        {
                            Detail_Sc_Label_Subtitle.Text = "No screenshots recorded.";
                            SetNavBadge(Detail_Button_Nav_Screenshots, "Screenshots", 0);
                            return;
                        }
                        for (int i = 0; i < entries.Count; i++)
                        {
                            var sc = entries[i];
                            var item = new ListViewItem(sc.GetTimestamp().ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                            item.SubItems.Add($"{sc.GetScreenshot().Length / 1024} KB");
                            item.Tag = i;
                            _screenshotCache[i] = sc.GetScreenshot();
                            Detail_Sc_ListView.Items.Add(item);
                        }
                        Detail_Sc_Label_Subtitle.Text = $"{Detail_Sc_ListView.Items.Count} screenshots — click to preview";
                        SetNavBadge(Detail_Button_Nav_Screenshots, "Screenshots", Detail_Sc_ListView.Items.Count);
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Sc_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        private void Detail_Sc_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Sc_ListView.SelectedItems.Count == 0) return;
            int idx = (int)Detail_Sc_ListView.SelectedItems[0].Tag;
            string time = Detail_Sc_ListView.SelectedItems[0].Text;

            if (_screenshotCache.TryGetValue(idx, out byte[]? cached)) { ShowScreenshot(cached, time); return; }

            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    byte[] bytes;
                    lock (_netLock)
                    {
                        _net.SendEncryptedStringToServer(
                            "GET_SCREENSHOT" + Protocol.Delimiters.Program + _agentId +
                            Protocol.Delimiters.Program + idx);
                        bytes = _net.ReceiveHeavyDecryptedMessageToBytes();
                    }
                    SafeInvoke(() => { _screenshotCache[idx] = bytes; ShowScreenshot(bytes, time); });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Sc_Label_Hint.Text = $"Failed to load image: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        private void ShowScreenshot(byte[] bytes, string time)
        {
            using MemoryStream ms = new(bytes);
            Detail_Sc_PictureBox.Image = Image.FromStream(ms);
            Detail_Sc_Label_Hint.Text = $"Captured: {time}";
            Detail_Sc_Button_Save.Enabled = true;
        }

        private void Detail_Sc_Button_Save_Click(object s, EventArgs e)
        {
            if (Detail_Sc_PictureBox.Image == null) return;
            using SaveFileDialog dlg = new();
            dlg.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            dlg.FileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}";
            if (dlg.ShowDialog() == DialogResult.OK)
                Detail_Sc_PictureBox.Image.Save(dlg.FileName);
        }

        // ══════════════════════════════════════════════════════════════════════
        // PROCESSES
        // ══════════════════════════════════════════════════════════════════════
        private void LoadProcesses()
        {
            Detail_Pr_ListView.Items.Clear();
            Detail_Pr_Label_Subtitle.Text = "Loading...";
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentMultipleProcessInfoo(FetchHeavy("PROCESS"));
                    var list = data.GetList();

                    SafeInvoke(() =>
                    {
                        if (list.Count == 0)
                        {
                            Detail_Pr_Label_Subtitle.Text = "No process data.";
                            SetNavBadge(Detail_Button_Nav_Processes, "Processes", 0);
                            return;
                        }

                        var chartData = new List<(string Name, double CpuSec)>();
                        foreach (var p in list)
                        {
                            string procName = p.GetProcessName();
                            if (string.IsNullOrWhiteSpace(procName)) continue;
                            chartData.Add((procName, Math.Round(p.GetWorkingTime() / 1000.0, 1)));
                        }
                        chartData.Sort((a, b) => b.CpuSec.CompareTo(a.CpuSec));

                        var pidLookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                        foreach (var p in list)
                            if (!string.IsNullOrWhiteSpace(p.GetProcessName()))
                                pidLookup[p.GetProcessName()] = p.GetPID();

                        foreach (var (procName, cpuSec) in chartData)
                        {
                            pidLookup.TryGetValue(procName, out int pid);
                            var item = new ListViewItem(procName);
                            item.SubItems.Add(pid > 0 ? pid.ToString() : "");
                            item.SubItems.Add(""); item.SubItems.Add("");
                            item.SubItems.Add(cpuSec >= 60 ? $"{cpuSec / 60:F1}m" : $"{cpuSec:F1}s");
                            Detail_Pr_ListView.Items.Add(item);
                        }

                        PopulateChart(chartData);
                        Detail_Pr_Label_Subtitle.Text = $"{Detail_Pr_ListView.Items.Count} processes — chart shows top non-system by CPU time";
                        SetNavBadge(Detail_Button_Nav_Processes, "Processes", Detail_Pr_ListView.Items.Count);
                        SetupProcessContextMenu();
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Pr_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        // ══════════════════════════════════════════════════════════════════════
        // RULES
        // ══════════════════════════════════════════════════════════════════════
        private string _currentRuleString = "";

        private void LoadRules()
        {
            Detail_Ru_ListView.Items.Clear();
            Detail_Ru_RichText.Clear();
            Detail_Ru_Label_Subtitle.Text = "Loading...";
            _btnEditRule.Enabled = false;
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    AgentSingleRuleo rule;
                    lock (_netLock)
                    {
                        _net.SendEncryptedStringToServer("GIVE_AGENT_CURRENT_RULE" + Protocol.Delimiters.Program + _agentId);
                        rule = new AgentSingleRuleo(_net.ReceiveHeavyDecryptedMessageToBytes());
                    }

                    SafeInvoke(() =>
                    {
                        if (string.IsNullOrWhiteSpace(rule.GetRule()))
                        {
                            Detail_Ru_Label_Subtitle.Text = "No rule assigned — click ⚙ Build Rule to create one.";
                            SetNavBadge(Detail_Button_Nav_Rules, "Rules", 0);
                            _currentRuleString = "";
                            _btnEditRule.Enabled = false;
                            return;
                        }

                        _currentRuleString = rule.GetRule();
                        _btnEditRule.Enabled = true;

                        var ruleItem = new ListViewItem("Current Rule");
                        ruleItem.SubItems.Add("Active");
                        ruleItem.SubItems.Add(rule.GetTimestamp().ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                        ruleItem.Tag = _currentRuleString;
                        ruleItem.SubItems[1].ForeColor = Color.FromArgb(34, 197, 94);
                        Detail_Ru_ListView.Items.Add(ruleItem);
                        Detail_Ru_Label_Subtitle.Text = "1 rule assigned";
                        SetNavBadge(Detail_Button_Nav_Rules, "Rules", 1);

                        RenderRuleBlocks(_currentRuleString);
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Ru_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        private void RenderRuleBlocks(string ruleString)
        {
            Detail_Ru_RichText.Clear();
            if (string.IsNullOrWhiteSpace(ruleString)) return;
            foreach (string rawLine in ruleString.Split('\n'))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;
                if (line.StartsWith("IF ", StringComparison.OrdinalIgnoreCase))
                {
                    AppendRuleSegment("  IF  ", Color.FromArgb(49, 55, 100), Color.FromArgb(147, 197, 253));
                    AppendRuleSegment(" " + DecodeCondition(line[3..]) + " \n", Color.FromArgb(30, 36, 80), Color.FromArgb(226, 232, 240));
                }
                else if (line.StartsWith("DO ", StringComparison.OrdinalIgnoreCase))
                {
                    AppendRuleSegment("  DO  ", Color.FromArgb(40, 90, 60), Color.FromArgb(134, 239, 172));
                    AppendRuleSegment(" " + line[3..] + " \n", Color.FromArgb(25, 60, 40), Color.FromArgb(226, 232, 240));
                }
                else if (line.Equals("AND", StringComparison.OrdinalIgnoreCase) || line.Equals("OR", StringComparison.OrdinalIgnoreCase))
                    AppendRuleSegment($"  {line.ToUpper()}  \n", Color.FromArgb(75, 50, 100), Color.FromArgb(196, 181, 253));
                else if (line.StartsWith("#"))
                    AppendRuleSegment("  # " + line[1..].Trim() + " \n", Color.FromArgb(45, 45, 45), Color.FromArgb(120, 120, 120));
                else
                    AppendRuleSegment("  " + line + " \n", Color.FromArgb(38, 38, 60), Color.FromArgb(148, 163, 184));
            }
        }

        private void AppendRuleSegment(string text, Color bgColor, Color fgColor)
        {
            int start = Detail_Ru_RichText.TextLength;
            Detail_Ru_RichText.AppendText(text);
            Detail_Ru_RichText.Select(start, text.Length);
            Detail_Ru_RichText.SelectionBackColor = bgColor;
            Detail_Ru_RichText.SelectionColor = fgColor;
            Detail_Ru_RichText.SelectionFont = new Font("Consolas", 10F, FontStyle.Bold);
        }

        private void Detail_Ru_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Ru_ListView.SelectedItems.Count == 0) return;
            RenderRuleBlocks(Detail_Ru_ListView.SelectedItems[0].Tag as string ?? "");
        }

        private void Detail_Ru_Button_Build_Click(object sender, EventArgs e) => OpenRuleBuilder("");

        private void OpenRuleBuilder(string existingRule)
        {
            using var builder = new RuleBuilderForm(existingRule);

            foreach (ListViewItem row in Detail_Pr_ListView.Items)
                if (!string.IsNullOrWhiteSpace(row.Text) &&
                    !row.Text.Equals("Agent", StringComparison.OrdinalIgnoreCase))
                    builder.KnownProcesses.Add(row.Text);

            if (builder.ShowDialog(this) != DialogResult.OK) return;

            string newRule = builder.GetResult() ?? "";
            if (string.IsNullOrWhiteSpace(newRule)) return;

            try
            {
                var ruleObj = new AgentSingleRuleo("1", newRule, DateTime.UtcNow);
                byte[] bytes = ruleObj.ToByteArray();
                _net.SendEncryptedStringToServer(
                    "INCOMING_MESSAGE" + Protocol.Delimiters.Program +
                    "ADD_LAST_RULE" + Protocol.Delimiters.Program +
                    _agentId);
                _net.SendHeavyEncryptedMessageFromBytes(bytes);
                string ack = _net.ReceiveDecryptedMessageToString();

                _currentRuleString = newRule;
                LoadRules();

                MessageBox.Show(
                    string.IsNullOrEmpty(existingRule) ? "Rule created successfully." : "Rule updated successfully.",
                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save rule: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // MESSAGES
        // ══════════════════════════════════════════════════════════════════════
        private void LoadMessages()
        {
            Detail_Ms_ListView.Items.Clear();
            Detail_Ms_RichText.Text = "Select a message above to view its content...";
            Detail_Ms_Label_Subtitle.Text = "Loading...";
            _isLoading = true;
            Task.Run(() =>
            {
                try
                {
                    var data = new AgentMultipleMessagess(FetchHeavy("MESSAGES"));
                    var list = data.GetList();

                    SafeInvoke(() =>
                    {
                        if (list.Count == 0)
                        {
                            Detail_Ms_Label_Subtitle.Text = "No messages recorded.";
                            SetNavBadge(Detail_Button_Nav_Messages, "Messages", 0);
                            return;
                        }
                        foreach (var m in list)
                        {
                            var item = new ListViewItem(m.GetID());
                            item.SubItems.Add(DecodeCondition(m.GetCondition()));
                            item.SubItems.Add(m.GetTimestampDateTime().ToString());
                            item.Tag = m.GetMessage();
                            Detail_Ms_ListView.Items.Add(item);
                        }
                        Detail_Ms_Label_Subtitle.Text = $"{Detail_Ms_ListView.Items.Count} messages — right-click to delete";
                        SetNavBadge(Detail_Button_Nav_Messages, "Messages", Detail_Ms_ListView.Items.Count);
                        SetupMessagesContextMenu();
                    });
                }
                catch (Exception ex) { SafeInvoke(() => Detail_Ms_Label_Subtitle.Text = $"Error: {ex.Message}"); }
                finally { _isLoading = false; }
            });
        }

        // ── Right-click context menu for delete (button is hidden in designer) ─
        private void SetupMessagesContextMenu()
        {
            var menu = new ContextMenuStrip();
            menu.BackColor = Color.FromArgb(28, 28, 45);
            menu.ForeColor = Color.FromArgb(226, 232, 240);
            menu.Font = new Font("Segoe UI", 9F);
            menu.Renderer = new DarkMenuRenderer();

            var deleteItem = new ToolStripMenuItem("🗑  Delete message");
            deleteItem.ForeColor = Color.FromArgb(251, 113, 133);
            deleteItem.Click += (s, e) => Detail_Ms_Button_Delete_Click(s, e);

            menu.Items.Add(deleteItem);
            menu.Opening += (s, e) =>
                deleteItem.Enabled = Detail_Ms_ListView.SelectedItems.Count > 0;

            Detail_Ms_ListView.ContextMenuStrip = menu;
        }

        private void Detail_Ms_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Ms_ListView.SelectedItems.Count == 0) return;
            Detail_Ms_RichText.Text = Detail_Ms_ListView.SelectedItems[0].Tag as string ?? "";
        }

        // Double-click → popup with full message content
        private void Detail_Ms_ListView_DoubleClick(object s, EventArgs e)
        {
            if (Detail_Ms_ListView.SelectedItems.Count == 0) return;
            string content = Detail_Ms_ListView.SelectedItems[0].Tag as string ?? "";
            string condition = Detail_Ms_ListView.SelectedItems[0].SubItems.Count > 1
                ? Detail_Ms_ListView.SelectedItems[0].SubItems[1].Text : "";

            using var dlg = new Form
            {
                Text = $"Message — {condition}",
                Size = new Size(700, 440),
                BackColor = Color.FromArgb(22, 22, 36),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9.5F),
                StartPosition = FormStartPosition.CenterParent,
                MinimumSize = new Size(400, 300),
            };
            var rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(38, 38, 60),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Consolas", 10F),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Text = content,
                Padding = new Padding(8),
            };
            dlg.Controls.Add(rtb);
            dlg.ShowDialog(this);
        }

        private void Detail_Ms_Button_Delete_Click(object s, EventArgs e)
        {
            if (Detail_Ms_ListView.SelectedItems.Count == 0) return;
            string id = Detail_Ms_ListView.SelectedItems[0].Text;
            if (MessageBox.Show($"Delete message {id}?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                lock (_netLock)
                {
                    _net.SendEncryptedStringToServer(
                        "DELETE_MESSAGE" + Protocol.Delimiters.Program + _agentId +
                        Protocol.Delimiters.Program + id);
                    _net.ReceiveDecryptedMessageToString();
                }
                LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete message: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}