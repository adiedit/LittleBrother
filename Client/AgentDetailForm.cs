using Network;
using Serialize_Protobuf_Management;
using System;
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

        // User-ignored processes (persists for this session, reset on close)
        private readonly HashSet<string> _ignoredProcesses = new(StringComparer.OrdinalIgnoreCase);

        // User-ignored domains for history chart
        private readonly HashSet<string> _ignoredDomains = new(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, int> _lastDomainCount = new();
        private readonly List<ListViewItem> _allHistoryItems = new();

        private static readonly HashSet<string> SystemProcesses = new(StringComparer.OrdinalIgnoreCase)
        {
            // Core system
            "System", "Idle", "Registry", "Secure System", "smss", "csrss", "wininit",
            "winlogon", "services", "lsass", "lsaiso", "dwm", "fontdrvhost",
            // Service infrastructure
            "svchost", "spoolsv", "SearchIndexer", "MsMpEng", "NisSrv", "WmiPrvSE",
            "dllhost", "taskhost", "taskhostw", "conhost", "audiodg", "sihost",
            // Shell / UI
            "ctfmon", "explorer", "ShellExperienceHost", "StartMenuExperienceHost",
            "SearchHost", "LockApp", "TextInputHost", "SecurityHealthSystray",
            "SecurityHealthService", "SgrmBroker", "RuntimeBroker",
            // Session / auth
            "LogonUI", "consent", "credentialEnrollmentManager",
            // GPU/driver processes
            "nvcontainer", "NVDisplay.Container", "nvsphelper64",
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
            BuildChart();
            PopulateOverview();

            Detail_Label_AgentTitle.Text = computerName;
            Detail_Label_AgentSub.Text = $"ID: {agentId}";

            // Wire search box keyboard shortcuts
            Detail_Hi_TextBox_Search.KeyDown += Detail_Hi_TextBox_Search_KeyDown;

            ShowPanel(Detail_GB_Overview, Detail_Button_Nav_Overview);
        }

        // ── Overview ──────────────────────────────────────────────────────────

        private void PopulateOverview()
        {
            Detail_Ov_Label_ComputerName_Val.Text = _computerName;
            Detail_Ov_Label_Username_Val.Text = _agentUserOnMachine;
            Detail_Ov_Label_OS_Val.Text = _agentOS;
            Detail_Ov_Label_IP_Val.Text = _agentIP;
            Detail_Ov_Label_Version_Val.Text = _agentVersion;
            Detail_Ov_Label_AgentID_Val.Text = _agentId;
            Detail_Ov_Label_LastSeen_Val.Text = _agentLastSeen;

            bool online = _agentStatus.Equals("Online", StringComparison.OrdinalIgnoreCase);
            Detail_Ov_Label_Status_Val.Text = _agentStatus;
            Detail_Ov_Label_Status_Val.ForeColor = online
                ? Color.FromArgb(34, 197, 94)
                : Color.FromArgb(239, 68, 68);
        }

        // ── Chart ─────────────────────────────────────────────────────────────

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

            // X axis — numeric indices, custom labels per bar
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(148, 163, 184);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 7.5F);
            area.AxisX.LabelStyle.Angle = -40;
            area.AxisX.LabelStyle.IsEndLabelVisible = true;
            area.AxisX.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.LineColor = Color.FromArgb(55, 55, 85);
            area.AxisX.IsMarginVisible = false;

            // Y axis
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
            // Use Int32 X so we control bar positions explicitly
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

            // Filter and pick top 15 non-system processes
            var filtered = new List<(string Name, double Cpu)>();
            foreach (var item in data)
                if (!SystemProcesses.Contains(item.Name) && !_ignoredProcesses.Contains(item.Name) && item.CpuSec > 0)
                    filtered.Add((item.Name, item.CpuSec));

            filtered.Sort((a, b) => b.Cpu.CompareTo(a.Cpu));
            int take = Math.Min(15, filtered.Count);
            if (take == 0) { Detail_Pr_Chart.Invalidate(); return; }

            // Clear custom labels and rebuild
            var area = Detail_Pr_Chart.ChartAreas["Main"];
            area.AxisX.CustomLabels.Clear();

            double max = 0;
            for (int i = 0; i < take; i++)
            {
                double val = filtered[i].Cpu;
                if (val > max) max = val;

                // Add point with explicit integer X position (1-based)
                var pt = new DataPoint();
                pt.XValue = i + 1;
                pt.YValues = new[] { val };
                pt.Color = Color.FromArgb(
                    Math.Max(70, 99 - i * 3),
                    Math.Max(70, 102 - i * 3),
                    255);
                pt.Label = val >= 60 ? $"{val / 60:F0}m" : $"{val:F0}s";
                s.Points.Add(pt);

                // Custom X label = process name
                // FromPosition/ToPosition are in axis units (1-based here)
                var lbl = new CustomLabel();
                lbl.FromPosition = i + 0.5;
                lbl.ToPosition = i + 1.5;
                lbl.Text = filtered[i].Name;
                lbl.ForeColor = Color.FromArgb(148, 163, 184);
                area.AxisX.CustomLabels.Add(lbl);
            }

            // Set axis range so bars span full width
            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = take + 0.5;
            area.AxisX.Interval = 1;

            // Y axis: always from 0, nice max
            double niceMax = max * 1.25;
            if (niceMax <= 0) niceMax = 10;
            double rawInterval = niceMax / 5.0;
            double mag = rawInterval > 0
                ? Math.Pow(10, Math.Floor(Math.Log10(rawInterval)))
                : 1;
            double niceInterval = Math.Ceiling(rawInterval / mag) * mag;

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = niceMax > 0 ? niceMax : 10;
            area.AxisY.IsStartedFromZero = true;
            area.AxisY.Interval = niceInterval > 0 ? niceInterval : 1;

            // Each bar gets 120px — force chart wider than scroll panel to trigger scrollbar
            int barWidth = 120;
            int chartWidth = take * barWidth + 300;
            Detail_Pr_Chart.Width = chartWidth;
            Detail_Pr_Chart.Size = new Size(chartWidth, Detail_Pr_Chart.Height);

            // AutoScrollMinSize drives the scrollbar — must exceed scroll panel width
            Detail_Panel_ChartScroll.AutoScroll = true;
            Detail_Panel_ChartScroll.AutoScrollMinSize = new Size(chartWidth, 0);

            Detail_Pr_Chart.Invalidate();
        }

        // ── Process ignore ────────────────────────────────────────────────────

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
                // Rebuild chart without this process
                var chartData = new List<(string Name, double CpuSec)>();
                foreach (ListViewItem row in Detail_Pr_ListView.Items)
                {
                    if (double.TryParse(
                        row.SubItems[4].Text.TrimEnd('s', 'm').Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double val))
                    {
                        bool isMinutes = row.SubItems[4].Text.EndsWith("m");
                        chartData.Add((row.Text, isMinutes ? val * 60 : val));
                    }
                }
                PopulateChart(chartData);
            };

            var unignoreItem = new ToolStripMenuItem("Remove ignore");
            unignoreItem.Click += (s, e) =>
            {
                if (Detail_Pr_ListView.SelectedItems.Count == 0) return;
                string name = Detail_Pr_ListView.SelectedItems[0].Text;
                _ignoredProcesses.Remove(name);
                // Restore row color
                Detail_Pr_ListView.SelectedItems[0].ForeColor = Color.FromArgb(226, 232, 240);
                foreach (ListViewItem.ListViewSubItem si in Detail_Pr_ListView.SelectedItems[0].SubItems)
                    si.ForeColor = Color.FromArgb(226, 232, 240);
                // Reload chart
                var chartData = new List<(string Name, double CpuSec)>();
                foreach (ListViewItem row in Detail_Pr_ListView.Items)
                {
                    if (double.TryParse(
                        row.SubItems[4].Text.TrimEnd('s', 'm').Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double val))
                    {
                        bool isMinutes = row.SubItems[4].Text.EndsWith("m");
                        chartData.Add((row.Text, isMinutes ? val * 60 : val));
                    }
                }
                PopulateChart(chartData);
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

            // Show correct item state on open
            menu.Opening += (s, e) =>
            {
                bool hasSelection = Detail_Pr_ListView.SelectedItems.Count > 0;
                ignoreItem.Enabled = hasSelection;
                unignoreItem.Enabled = hasSelection && hasSelection &&
                    _ignoredProcesses.Contains(Detail_Pr_ListView.SelectedItems[0]?.Text ?? "");
                clearItem.Enabled = _ignoredProcesses.Count > 0;
            };

            Detail_Pr_ListView.ContextMenuStrip = menu;

            // Re-apply dim color to already-ignored rows after reload
            foreach (ListViewItem row in Detail_Pr_ListView.Items)
                if (_ignoredProcesses.Contains(row.Text))
                    StyleIgnoredRow(row);
        }

        private static void StyleIgnoredRow(ListViewItem row)
        {
            row.ForeColor = Color.FromArgb(75, 75, 95);
            foreach (ListViewItem.ListViewSubItem si in row.SubItems)
                si.ForeColor = Color.FromArgb(75, 75, 95);
        }

        // ── Nav ───────────────────────────────────────────────────────────────

        private void ShowPanel(GroupBox target, Button activeBtn)
        {
            foreach (GroupBox gb in new[] {
                Detail_GB_Overview, Detail_GB_History, Detail_GB_Keylogs,
                Detail_GB_Screenshots, Detail_GB_Processes, Detail_GB_Rules,
                Detail_GB_Messages, Detail_GB_Support })
                gb.Visible = (gb == target);

            _activeGB = target;

            foreach (Button b in new[] {
                Detail_Button_Nav_Overview, Detail_Button_Nav_History,
                Detail_Button_Nav_Keylogs, Detail_Button_Nav_Screenshots,
                Detail_Button_Nav_Processes, Detail_Button_Nav_Rules,
                Detail_Button_Nav_Messages, Detail_Button_Nav_Support })
            {
                bool active = (b == activeBtn);
                b.BackColor = active ? Color.FromArgb(99, 102, 241) : Color.FromArgb(38, 38, 60);
                b.FlatAppearance.BorderColor = b.BackColor;
                b.ForeColor = Color.White;
            }
        }

        private void Detail_Button_Nav_Overview_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Overview, Detail_Button_Nav_Overview);
        }
        private void Detail_Button_Nav_History_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_History, Detail_Button_Nav_History);
            LoadHistory();
        }
        private void Detail_Button_Nav_Keylogs_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Keylogs, Detail_Button_Nav_Keylogs);
            LoadKeylogs();
        }
        private void Detail_Button_Nav_Screenshots_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Screenshots, Detail_Button_Nav_Screenshots);
            LoadScreenshots();
        }
        private void Detail_Button_Nav_Processes_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Processes, Detail_Button_Nav_Processes);
            LoadProcesses();
        }
        private void Detail_Button_Nav_Rules_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Rules, Detail_Button_Nav_Rules);
            LoadRules();
        }
        private void Detail_Button_Nav_Messages_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Messages, Detail_Button_Nav_Messages);
            LoadMessages();
        }
        private void Detail_Button_Nav_Support_Click(object s, EventArgs e)
        {
            ShowPanel(Detail_GB_Support, Detail_Button_Nav_Support);
            LoadSupport();
        }

        private void Detail_Button_Refresh_Click(object s, EventArgs e)
        {
            if (_activeGB == Detail_GB_History) LoadHistory();
            else if (_activeGB == Detail_GB_Keylogs) LoadKeylogs();
            else if (_activeGB == Detail_GB_Screenshots) LoadScreenshots();
            else if (_activeGB == Detail_GB_Processes) LoadProcesses();
            else if (_activeGB == Detail_GB_Rules) LoadRules();
            else if (_activeGB == Detail_GB_Messages) LoadMessages();
            else if (_activeGB == Detail_GB_Support) LoadSupport();
        }

        private void Detail_Button_Back_Click(object s, EventArgs e) => Close();

        // ── Helpers ───────────────────────────────────────────────────────────

        // Sends GIVE_ALL | agentId | dataType and receives heavy protobuf bytes
        // Matches server: case "GIVE_ALL": net.SendHeavyEncryptedMessageFromBytes(...)
        private byte[] FetchHeavy(string dataType)
        {
            _net.SendEncryptedStringToServer(
                "GIVE_ALL" + Protocol.Delimiters.Program +
                _agentId + Protocol.Delimiters.Program +
                dataType);
            return _net.ReceiveHeavyDecryptedMessageToBytes();
        }

        // Sends GIVE_AGENT_INFO | agentId and receives heavy protobuf bytes
        // Matches server: case "GIVE_AGENT_INFO": net.SendHeavyEncryptedMessageFromBytes(...)
        private byte[] FetchAgentInfo()
        {
            _net.SendEncryptedStringToServer(
                "GIVE_AGENT_INFO" + Protocol.Delimiters.Program + _agentId);
            return _net.ReceiveHeavyDecryptedMessageToBytes();
        }

        private static string[] Fields(string entry) =>
            entry.Split(Protocol.Delimiters.Field);

        private static void StyleListItem(ListViewItem item, Color fg)
        {
            item.ForeColor = fg;
            foreach (ListViewItem.ListViewSubItem si in item.SubItems)
                si.ForeColor = fg;
        }

        // ── History ───────────────────────────────────────────────────────────

        private void LoadHistory()
        {
            Detail_Hi_ListView.Items.Clear();
            Detail_Hi_Label_Subtitle.Text = "Loading...";
            try
            {
                var data = new AgentMultipleHistoryDumpo(FetchHeavy("HISTORYDUMP"));
                var list = data.GetList();
                if (list.Count == 0) { Detail_Hi_Label_Subtitle.Text = "No history recorded."; return; }

                // Count domain visits
                var domainCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (var h in list)
                {
                    var item = new ListViewItem(h.GetTitle());   // col 0: Title
                    item.SubItems.Add(h.GetSite());                       // col 1: URL
                    item.SubItems.Add(h.GetTimestamp().ToDateTime().ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")); // col 2: Time
                    item.SubItems.Add(h.GetBrowser());                    // col 3: Browser
                    item.Tag = h.GetCondition();                          // tag: condition (for filtering)
                    Detail_Hi_ListView.Items.Add(item);

                    // Extract domain from URL
                    string domain = ExtractDomain(h.GetSite());
                    if (!string.IsNullOrEmpty(domain))
                    {
                        domainCount.TryGetValue(domain, out int count);
                        domainCount[domain] = count + 1;
                    }
                }

                // Cache all items for search filtering
                _allHistoryItems.Clear();
                foreach (ListViewItem item in Detail_Hi_ListView.Items)
                    _allHistoryItems.Add(item);

                Detail_Hi_Label_Subtitle.Text = $"{Detail_Hi_ListView.Items.Count} history entries";
                PopulateHistoryChart(domainCount);
                SetupHistoryChartContextMenu();
            }
            catch (Exception ex) { Detail_Hi_Label_Subtitle.Text = $"Error: {ex.Message}"; }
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
                string site = Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text;
                string domain = ExtractDomain(site);
                if (string.IsNullOrEmpty(domain)) return;
                _ignoredDomains.Add(domain);
                // Dim all matching rows
                foreach (ListViewItem row in Detail_Hi_ListView.Items)
                    if (ExtractDomain(row.SubItems[1].Text).Equals(domain, StringComparison.OrdinalIgnoreCase))
                        StyleIgnoredRow(row);
                PopulateHistoryChart(_lastDomainCount);
            };

            var unignoreItem = new ToolStripMenuItem("Remove ignore");
            unignoreItem.Click += (s, e) =>
            {
                if (Detail_Hi_ListView.SelectedItems.Count == 0) return;
                string site = Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text;
                string domain = ExtractDomain(site);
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
                bool hasSelection = Detail_Hi_ListView.SelectedItems.Count > 0;
                string domain = hasSelection
                    ? ExtractDomain(Detail_Hi_ListView.SelectedItems[0].SubItems[1].Text)
                    : "";
                ignoreItem.Enabled = hasSelection && !string.IsNullOrEmpty(domain);
                unignoreItem.Enabled = hasSelection && _ignoredDomains.Contains(domain);
                clearItem.Enabled = _ignoredDomains.Count > 0;
            };

            Detail_Hi_ListView.ContextMenuStrip = menu;

            // Re-apply dim color to already-ignored rows after reload
            foreach (ListViewItem row in Detail_Hi_ListView.Items)
            {
                string domain = ExtractDomain(row.SubItems[1].Text);
                if (_ignoredDomains.Contains(domain))
                    StyleIgnoredRow(row);
            }
        }

        private static string ExtractDomain(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            try
            {
                if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    url = "https://" + url;
                var uri = new Uri(url);
                string host = uri.Host.ToLowerInvariant();
                // Strip www.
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

            // Cache for re-render after ignore changes
            _lastDomainCount = domainCount;

            // Sort by visit count, take top 20 excluding ignored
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
                pt.Color = Color.FromArgb(
                    Math.Max(70, 99 - i * 3),
                    Math.Max(70, 102 - i * 3),
                    255);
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

            // Resize chart for scroll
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
                // Restore all items
                foreach (ListViewItem item in _allHistoryItems)
                {
                    item.ForeColor = Color.FromArgb(226, 232, 240);
                    foreach (ListViewItem.ListViewSubItem si in item.SubItems)
                        si.ForeColor = Color.FromArgb(226, 232, 240);
                    Detail_Hi_ListView.Items.Add(item);
                }
                Detail_Hi_Label_Subtitle.Text = $"{_allHistoryItems.Count} history entries";
            }
            else
            {
                // Show only matching items
                foreach (ListViewItem item in _allHistoryItems)
                {
                    bool match = item.Text.ToLowerInvariant().Contains(q)          // Title
                        || (item.SubItems.Count > 1 && item.SubItems[1].Text.ToLowerInvariant().Contains(q))  // URL
                        || (item.SubItems.Count > 2 && item.SubItems[2].Text.ToLowerInvariant().Contains(q))  // Time
                        || (item.SubItems.Count > 3 && item.SubItems[3].Text.ToLowerInvariant().Contains(q))  // Browser
                        || (item.Tag is string tag && tag.ToLowerInvariant().Contains(q));                    // Condition
                    if (match)
                        Detail_Hi_ListView.Items.Add(item);
                }
                Detail_Hi_Label_Subtitle.Text = $"{Detail_Hi_ListView.Items.Count} of {_allHistoryItems.Count} entries match " + q;
            }

            Detail_Hi_ListView.EndUpdate();
        }

        private void Detail_Hi_TextBox_Search_KeyDown(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
                Detail_Hi_Button_Search_Click(s, EventArgs.Empty);
            else if (e.KeyCode == Keys.Escape)
            {
                Detail_Hi_TextBox_Search.Clear();
                Detail_Hi_Button_Search_Click(s, EventArgs.Empty);
            }
        }

        // ── Keylogs ───────────────────────────────────────────────────────────

        private void LoadKeylogs()
        {
            Detail_Kl_ListView.Items.Clear();
            Detail_Kl_RichText.Text = "Select a session above to view full keystrokes...";
            Detail_Kl_Label_Subtitle.Text = "Loading...";
            try
            {
                var data = new AgentMultipleKeylogIntervalo(FetchHeavy("KEYLOG"));
                var list = data.GetList();
                if (list.Count == 0) { Detail_Kl_Label_Subtitle.Text = "No keylogs recorded."; return; }
                foreach (var k in list)
                {
                    string full = k.GetKeyInterval();
                    string preview = full.Length > 80 ? full[..80] + "…" : full;
                    var item = new ListViewItem(k.GetCondition());
                    item.SubItems.Add(k.GetTimestamp().ToDateTime().ToString());
                    item.SubItems.Add(preview);
                    item.Tag = full;
                    Detail_Kl_ListView.Items.Add(item);
                }
                Detail_Kl_Label_Subtitle.Text = $"{Detail_Kl_ListView.Items.Count} sessions — click to expand";
            }
            catch (Exception ex) { Detail_Kl_Label_Subtitle.Text = $"Error: {ex.Message}"; }
        }

        private void Detail_Kl_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Kl_ListView.SelectedItems.Count == 0) return;
            Detail_Kl_RichText.Text = Detail_Kl_ListView.SelectedItems[0].Tag as string ?? "";
        }

        // ── Screenshots ───────────────────────────────────────────────────────

        private void LoadScreenshots()
        {
            Detail_Sc_ListView.Items.Clear();
            _screenshotCache.Clear();
            Detail_Sc_PictureBox.Image = null;
            Detail_Sc_Button_Save.Enabled = false;
            Detail_Sc_Label_Hint.Text = "Select a screenshot from the list to preview";
            Detail_Sc_Label_Subtitle.Text = "Loading...";
            try
            {
                var screenshotsData = new AgentMultipleScreenShoto(FetchHeavy("SCREENSHOTS"));
                var screenshotEntries = screenshotsData.GetList();
                if (screenshotEntries.Count == 0) { Detail_Sc_Label_Subtitle.Text = "No screenshots recorded."; return; }
                for (int i = 0; i < screenshotEntries.Count; i++)
                {
                    var sc = screenshotEntries[i];
                    var item = new ListViewItem(sc.GetTimestamp().ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                    long sizeKb = sc.GetScreenshot().Length / 1024;
                    item.SubItems.Add($"{sizeKb} KB");
                    item.Tag = i;
                    // Cache the image bytes immediately since they came with the list
                    _screenshotCache[i] = sc.GetScreenshot();
                    Detail_Sc_ListView.Items.Add(item);
                }
                Detail_Sc_Label_Subtitle.Text = $"{Detail_Sc_ListView.Items.Count} screenshots — click to preview";
            }
            catch (Exception ex) { Detail_Sc_Label_Subtitle.Text = $"Error: {ex.Message}"; }
        }

        private void Detail_Sc_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Sc_ListView.SelectedItems.Count == 0) return;
            int idx = (int)Detail_Sc_ListView.SelectedItems[0].Tag;
            string time = Detail_Sc_ListView.SelectedItems[0].Text;

            if (_screenshotCache.TryGetValue(idx, out byte[]? cached))
            { ShowScreenshot(cached, time); return; }

            try
            {
                _net.SendEncryptedStringToServer(
                    "GET_SCREENSHOT" + Protocol.Delimiters.Program + _agentId +
                    Protocol.Delimiters.Program + idx);
                byte[] bytes = _net.ReceiveHeavyDecryptedMessageToBytes();
                _screenshotCache[idx] = bytes;
                ShowScreenshot(bytes, time);
            }
            catch (Exception ex)
            {
                Detail_Sc_Label_Hint.Text = $"Failed to load image: {ex.Message}";
            }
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

        // ── Processes ─────────────────────────────────────────────────────────

        private void LoadProcesses()
        {
            Detail_Pr_ListView.Items.Clear();
            Detail_Pr_Label_Subtitle.Text = "Loading...";
            try
            {
                var data = new AgentMultipleProcessInfoo(FetchHeavy("PROCESS"));
                var list = data.GetList();
                if (list.Count == 0) { Detail_Pr_Label_Subtitle.Text = "No process data."; return; }

                var chartData = new List<(string Name, double CpuSec)>();
                foreach (var p in list)
                {
                    string procName = p.GetProcessName();
                    if (string.IsNullOrWhiteSpace(procName)) continue;

                    // WorkingTime is in milliseconds — convert to seconds
                    double cpuSec = Math.Round(p.GetWorkingTime() / 1000.0, 1);
                    chartData.Add((procName, cpuSec));
                }

                // Sort by CPU time descending so top consumers appear first
                chartData.Sort((a, b) => b.CpuSec.CompareTo(a.CpuSec));

                // Build PID lookup for display
                var pidLookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in list)
                    if (!string.IsNullOrWhiteSpace(p.GetProcessName()))
                        pidLookup[p.GetProcessName()] = p.GetPID();

                foreach (var (procName, cpuSec) in chartData)
                {
                    pidLookup.TryGetValue(procName, out int pid);
                    var item = new ListViewItem(procName);
                    item.SubItems.Add(pid > 0 ? pid.ToString() : "");
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    item.SubItems.Add(cpuSec >= 60
                        ? $"{cpuSec / 60:F1}m"
                        : $"{cpuSec:F1}s");
                    Detail_Pr_ListView.Items.Add(item);
                }

                PopulateChart(chartData);
                Detail_Pr_Label_Subtitle.Text =
                    $"{Detail_Pr_ListView.Items.Count} processes — chart shows top non-system by CPU time";
                SetupProcessContextMenu();
            }
            catch (Exception ex) { Detail_Pr_Label_Subtitle.Text = $"Error: {ex.Message}"; }
        }

        // ── Rules ─────────────────────────────────────────────────────────────

        private string _currentRuleString = "";

        private void LoadRules()
        {
            Detail_Ru_ListView.Items.Clear();
            Detail_Ru_RichText.Clear();
            Detail_Ru_Label_Subtitle.Text = "Loading...";
            try
            {
                _net.SendEncryptedStringToServer("GIVE_AGENT_CURRENT_RULE" + Protocol.Delimiters.Program + _agentId);
                var rule = new AgentSingleRuleo(_net.ReceiveHeavyDecryptedMessageToBytes());
                if (string.IsNullOrWhiteSpace(rule.GetRule()))
                {
                    Detail_Ru_Label_Subtitle.Text = "No rule assigned — click ⚙ Build / Edit Rule to create one.";
                    _currentRuleString = "";
                    return;
                }
                _currentRuleString = rule.GetRule();

                var ruleItem = new ListViewItem("Current Rule");
                ruleItem.SubItems.Add("Active");
                ruleItem.SubItems.Add(rule.GetTimestamp().ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                ruleItem.Tag = _currentRuleString;
                ruleItem.SubItems[1].ForeColor = Color.FromArgb(34, 197, 94);
                Detail_Ru_ListView.Items.Add(ruleItem);
                Detail_Ru_Label_Subtitle.Text = "1 rule assigned";

                RenderRuleBlocks(_currentRuleString);
            }
            catch (Exception ex) { Detail_Ru_Label_Subtitle.Text = $"Error: {ex.Message}"; }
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
                    AppendRuleSegment(" " + line[3..] + " \n", Color.FromArgb(30, 36, 80), Color.FromArgb(226, 232, 240));
                }
                else if (line.StartsWith("DO ", StringComparison.OrdinalIgnoreCase))
                {
                    AppendRuleSegment("  DO  ", Color.FromArgb(40, 90, 60), Color.FromArgb(134, 239, 172));
                    AppendRuleSegment(" " + line[3..] + " \n", Color.FromArgb(25, 60, 40), Color.FromArgb(226, 232, 240));
                }
                else if (line.Equals("AND", StringComparison.OrdinalIgnoreCase) ||
                         line.Equals("OR", StringComparison.OrdinalIgnoreCase))
                {
                    AppendRuleSegment($"  {line.ToUpper()}  \n", Color.FromArgb(75, 50, 100), Color.FromArgb(196, 181, 253));
                }
                else if (line.StartsWith("#"))
                {
                    AppendRuleSegment("  # " + line[1..].Trim() + " \n", Color.FromArgb(45, 45, 45), Color.FromArgb(120, 120, 120));
                }
                else
                {
                    AppendRuleSegment("  " + line + " \n", Color.FromArgb(38, 38, 60), Color.FromArgb(148, 163, 184));
                }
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

        private void Detail_Ru_Button_Build_Click(object sender, EventArgs e)
        {
            using var builder = new RuleBuilderForm(_currentRuleString);
            // Pass known process names for quick-pick (exclude the agent itself)
            foreach (ListViewItem row in Detail_Pr_ListView.Items)
                if (!string.IsNullOrWhiteSpace(row.Text) &&
                    !row.Text.Equals("Agent", StringComparison.OrdinalIgnoreCase))
                    builder.KnownProcesses.Add(row.Text);
            if (builder.ShowDialog(this) != DialogResult.OK) return;

            string newRule = builder.GetResult() ?? "";
            if (string.IsNullOrWhiteSpace(newRule)) return;

            try
            {
                // Send rule to server
                // Send rule bytes via INCOMING_MESSAGE | ADD_LAST_RULE | agentId
                var ruleObj = new Serialize_Protobuf_Management.AgentSingleRuleo("1", newRule, DateTime.UtcNow);
                byte[] ruleBytes = ruleObj.ToByteArray();
                _net.SendEncryptedStringToServer(
                    "INCOMING_MESSAGE" + Protocol.Delimiters.Program +
                    "ADD_LAST_RULE" + Protocol.Delimiters.Program +
                    _agentId);
                _net.SendHeavyEncryptedMessageFromBytes(ruleBytes);
                string ack = _net.ReceiveDecryptedMessageToString();

                _currentRuleString = newRule;
                LoadRules();

                MessageBox.Show("Rule saved successfully.", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save rule: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Messages ──────────────────────────────────────────────────────────

        private void LoadMessages()
        {
            Detail_Ms_ListView.Items.Clear();
            Detail_Ms_RichText.Text = "Select a message above to view its content...";
            Detail_Ms_Button_Delete.Enabled = false;
            Detail_Ms_Label_Subtitle.Text = "Loading...";
            try
            {
                var data = new AgentMultipleMessagess(FetchHeavy("MESSAGES"));
                var list = data.GetList();
                if (list.Count == 0) { Detail_Ms_Label_Subtitle.Text = "No messages recorded."; return; }
                foreach (var m in list)
                {
                    var item = new ListViewItem(m.GetID());
                    item.SubItems.Add(m.GetCondition());
                    item.SubItems.Add(m.GetTimestamp().ToDateTime().ToString());
                    item.Tag = m.GetMessage();
                    Detail_Ms_ListView.Items.Add(item);
                }
                Detail_Ms_Label_Subtitle.Text = $"{Detail_Ms_ListView.Items.Count} messages";
            }
            catch (Exception ex) { Detail_Ms_Label_Subtitle.Text = $"Error: {ex.Message}"; }
        }

        private void Detail_Ms_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Ms_ListView.SelectedItems.Count == 0)
            { Detail_Ms_Button_Delete.Enabled = false; return; }
            Detail_Ms_RichText.Text = Detail_Ms_ListView.SelectedItems[0].Tag as string ?? "";
            Detail_Ms_Button_Delete.Enabled = true;
        }

        private void Detail_Ms_Button_Delete_Click(object s, EventArgs e)
        {
            if (Detail_Ms_ListView.SelectedItems.Count == 0) return;
            string id = Detail_Ms_ListView.SelectedItems[0].Text;
            try
            {
                _net.SendEncryptedStringToServer(
                    "DELETE_MESSAGE" + Protocol.Delimiters.Program + _agentId +
                    Protocol.Delimiters.Program + id);
                _net.ReceiveDecryptedMessageToString(); // consume ACK
                LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete message: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Support ───────────────────────────────────────────────────────────

        private void LoadSupport()
        {
            Detail_Su_ListView.Items.Clear();
            Detail_Su_RichText.Text = "Select a request above to view its content...";
            Detail_Su_Button_Resolve.Enabled = false;
            Detail_Su_Label_Subtitle.Text = "Loading...";
            try
            {
                var supportData = new AgentMultipleMessagess(FetchHeavy("SUPPORT"));
                var supportList = supportData.GetList();
                if (supportList.Count == 0) { Detail_Su_Label_Subtitle.Text = "No support requests."; return; }
                foreach (var s in supportList)
                {
                    bool resolved = s.GetCondition().Equals("Resolved", StringComparison.OrdinalIgnoreCase);
                    var item = new ListViewItem(s.GetID());
                    item.SubItems.Add(s.GetTimestamp().ToDateTime().ToString());
                    item.SubItems.Add(resolved ? "Resolved" : "Pending");
                    item.Tag = s.GetMessage();
                    item.SubItems[2].ForeColor = resolved
                        ? Color.FromArgb(34, 197, 94)
                        : Color.FromArgb(251, 113, 133);
                    Detail_Su_ListView.Items.Add(item);
                }
                Detail_Su_Label_Subtitle.Text = $"{Detail_Su_ListView.Items.Count} support requests";
            }
            catch (Exception ex) { Detail_Su_Label_Subtitle.Text = $"Error: {ex.Message}"; }
        }

        private void Detail_Su_ListView_SelectedIndexChanged(object s, EventArgs e)
        {
            if (Detail_Su_ListView.SelectedItems.Count == 0)
            { Detail_Su_Button_Resolve.Enabled = false; return; }
            Detail_Su_RichText.Text = Detail_Su_ListView.SelectedItems[0].Tag as string ?? "";
            bool resolved = Detail_Su_ListView.SelectedItems[0].SubItems[2].Text
                .Equals("Resolved", StringComparison.OrdinalIgnoreCase);
            Detail_Su_Button_Resolve.Enabled = !resolved;
        }

        private void Detail_Su_Button_Resolve_Click(object s, EventArgs e)
        {
            if (Detail_Su_ListView.SelectedItems.Count == 0) return;
            string id = Detail_Su_ListView.SelectedItems[0].Text;
            try
            {
                _net.SendEncryptedStringToServer(
                    "RESOLVE_SUPPORT" + Protocol.Delimiters.Program + _agentId +
                    Protocol.Delimiters.Program + id);
                _net.ReceiveDecryptedMessageToString(); // consume ACK
                LoadSupport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to resolve request: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}