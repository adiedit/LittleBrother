using System;
using Crypto;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Client
{
    public partial class RuleBuilderForm : Form
    {
        // ── Block definitions ─────────────────────────────────────────────────
        public enum BlockCategory { Control, Action, Logic }
        public enum SlotType { Text, ConditionDropdown, ActionDropdown }
        // How this block attaches to its parent
        public enum ConnectSide { Bottom, Right }

        public class SlotDef
        {
            public string Label { get; set; } = "";
            public SlotType Type { get; set; } = SlotType.Text;
            public string[] Options { get; set; } = Array.Empty<string>();
        }

        public class BlockDef
        {
            public string Id { get; set; } = "";
            public string Label { get; set; } = "";
            public BlockCategory Category { get; set; }
            public Color BlockColor { get; set; }
            public SlotDef[] SlotDefs { get; set; } = Array.Empty<SlotDef>();
            public string[] Slots => SlotDefs.Select(s => s.Label).ToArray();
            public string[] Defaults => SlotDefs.Select(s => s.Options.Length > 0 ? s.Options[0] : "").ToArray();
            // Which side does this block snap onto its parent?
            public ConnectSide SnapSide { get; set; } = ConnectSide.Bottom;
        }

        // ── Block instance ────────────────────────────────────────────────────
        private class BlockInstance
        {
            public BlockDef Def { get; set; } = null!;
            public Point Location { get; set; }
            public string[] Values { get; set; } = Array.Empty<string>();
            public BlockInstance? ConnectedTo { get; set; }
            public ConnectSide Side { get; set; } = ConnectSide.Bottom;

            public int Width => Math.Max(260, 160 + Def.SlotDefs.Sum(s => SlotMinWidth(s) + 12));
            public int Height => 46;

            private static int SlotMinWidth(SlotDef s) =>
                s.Type == SlotType.Text ? 160 :
                s.Options.Max(o => o.Length) * 9 + 40;
        }

        private const int SnapDistance = 28;
        private const int BlockGap = 4;
        private const int CIndent = 28;
        private const int CChildGap = 4;
        private const int CBottomH = 22;

        // ── Option lists ──────────────────────────────────────────────────────
        private static readonly string[] ConditionOptions =
        {
            "System.IsFocused(Browsers)",
            "System.IsFocused(ProcessName)",
            "System.IsWindowOpened(Browsers)",
            "System.IsWindowOpened(ProcessName)",
            "System.IsProcessRunning(Browsers)",
            "System.IsProcessRunning(ProcessName)",
            "Browser.IsPrivateMode()",
            "Browser.CurrentSite == \"Site\"",
            "Games.PlayTime(Seconds)",
        };

        private static readonly string[] ActionOptions =
        {
            "Special.SendMessage(message)",
            "Browser.HistoryDump()",
            "System.StartKeyLog()",
            "System.StopKeyLog()",
            "System.ScreenShotActiveWindow()",
            "System.ScreenShotDesktop()",
            "System.KillProcess(Browser)",
            "System.KillProcess(ProcessName)",
            "System.ShowMessage(message)",
            "System.GetCurrentWorkingProcesses()",
            "Games.KillAll()",
        };

        // ── Palette ───────────────────────────────────────────────────────────
        private static readonly BlockDef[] Palette =
        {
            new BlockDef { Id="if", Label="IF", Category=BlockCategory.Control, BlockColor=Color.FromArgb(220,120,0), SnapSide=ConnectSide.Bottom,
                SlotDefs=new[]{ new SlotDef { Label="condition", Type=SlotType.ConditionDropdown, Options=ConditionOptions } } },

            new BlockDef { Id="and", Label="AND", Category=BlockCategory.Logic, BlockColor=Color.FromArgb(180,80,0), SnapSide=ConnectSide.Right,
                SlotDefs=new[]{ new SlotDef { Label="condition", Type=SlotType.ConditionDropdown, Options=ConditionOptions } } },

            new BlockDef { Id="action", Label="ACTION", Category=BlockCategory.Action, BlockColor=Color.FromArgb(30,160,75), SnapSide=ConnectSide.Bottom,
                SlotDefs=new[]{ new SlotDef { Label="action", Type=SlotType.ActionDropdown, Options=ActionOptions } } },

            // Every — repeat an action on a timer (e.g. every 60 seconds), snaps inside IF like actions
            new BlockDef { Id="every", Label="EVERY", Category=BlockCategory.Action, BlockColor=Color.FromArgb(60,80,200), SnapSide=ConnectSide.Bottom,
                SlotDefs=new[]{ new SlotDef { Label="seconds", Type=SlotType.Text, Options=Array.Empty<string>() } } },

            new BlockDef { Id="comment", Label="# comment", Category=BlockCategory.Logic, BlockColor=Color.FromArgb(75,75,75), SnapSide=ConnectSide.Bottom,
                SlotDefs=new[]{ new SlotDef { Label="text", Type=SlotType.Text, Options=Array.Empty<string>() } } },
        };

        // ── State ─────────────────────────────────────────────────────────────
        private readonly List<BlockInstance> _canvas = new();
        private BlockInstance? _dragging;
        private Point _dragOffset;
        private BlockInstance? _snapTarget;
        private ConnectSide _snapSide;
        private string? _result;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<string> KnownProcesses { get; set; } = new();

        // ── UI ────────────────────────────────────────────────────────────────
        private Panel _palettePanel = null!;
        private Panel _canvasPanel = null!;
        private RichTextBox _previewBox = null!;
        private Label _canvasHint = null!;
        private Panel _splitterL = null!;
        private Panel _splitterR = null!;

        // ── Splitter state ────────────────────────────────────────────────────
        private int _palW = 200;
        private int _preW = 300;
        private bool _draggingL = false;
        private bool _draggingR = false;
        private int _dragStartX;
        private int _dragStartPalW;
        private int _dragStartPreW;
        private const int SplitterW = 5;
        private const int PanelMinW = 120;

        // ── Zoom ──────────────────────────────────────────────────────────────
        private float _zoom = 1.0f;
        private const float ZoomMin = 0.25f;
        private const float ZoomMax = 2.0f;
        private const float ZoomStep = 0.1f;
        private TextBox _zoomBox = null!;

        // ── Pan ───────────────────────────────────────────────────────────────
        private PointF _panOffset = PointF.Empty;
        private bool _panning = false;
        private Point _panStart;
        private PointF _panOffsetStart;
        private bool _dragMoved = false;

        private static readonly Color BgDark = Color.FromArgb(18, 18, 30);
        private static readonly Color Surface = Color.FromArgb(28, 28, 45);
        private static readonly Color Elevated = Color.FromArgb(38, 38, 60);
        private static readonly Color Indigo = Color.FromArgb(99, 102, 241);
        private static readonly Color TextBright = Color.FromArgb(226, 232, 240);
        private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public string? GetResult() => _result;

        public RuleBuilderForm(string existingRule = "")
        {
            BuildUI();
            if (!string.IsNullOrWhiteSpace(existingRule))
                ParseRule(existingRule);
            RefreshCanvas();
            RefreshPreview();
        }

        // ══════════════════════════════════════════════════════════════════════
        // UI BUILD
        // ══════════════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            Text = "LittleBrother — Rule Builder";
            BackColor = BgDark;
            ClientSize = new Size(1400, 820);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;

            Controls.Add(new Label { Text = "Rule Builder", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = TextBright, Location = new Point(16, 16), AutoSize = true });
            Controls.Add(new Label { Text = "Drag blocks from the palette  •  Double-click to edit values  •  Right-click to remove", Font = new Font("Segoe UI", 8.5F), ForeColor = TextMuted, Location = new Point(16, 42), AutoSize = true });

            var palScroll = new Panel { Location = new Point(0, 68), Width = 200, BackColor = Surface, AutoScroll = true };
            palScroll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _palettePanel = new SmoothPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Surface };
            palScroll.Controls.Add(_palettePanel);
            Controls.Add(palScroll);
            BuildPalette();

            _splitterL = new Panel { BackColor = Color.FromArgb(55, 55, 85), Width = SplitterW, Cursor = Cursors.VSplit };
            _splitterL.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _splitterL.MouseDown += Splitter_MouseDown;
            _splitterL.MouseMove += Splitter_MouseMove;
            _splitterL.MouseUp += Splitter_MouseUp;
            Controls.Add(_splitterL);

            _canvasPanel = new SmoothPanel { BackColor = BgDark, AutoScroll = false };
            _canvasPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _canvasPanel.Paint += Canvas_Paint;
            _canvasPanel.MouseDown += Canvas_MouseDown;
            _canvasPanel.MouseMove += Canvas_MouseMove;
            _canvasPanel.MouseUp += Canvas_MouseUp;
            _canvasPanel.AllowDrop = true;
            _canvasPanel.DragEnter += (s, e) => { if (e.Data?.GetData(typeof(BlockInstance)) is BlockInstance) e.Effect = DragDropEffects.Copy; };
            _canvasPanel.DragDrop += Canvas_DragDrop;
            Controls.Add(_canvasPanel);

            _canvasHint = new Label { Text = "← Drag blocks from the palette", Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(45, 45, 65), AutoSize = true, Location = new Point(60, 120) };
            _canvasPanel.Controls.Add(_canvasHint);

            var zoomBar = new Panel { BackColor = Surface, Height = 28, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            var btnZoomOut = new Button { Text = "−", BackColor = Elevated, ForeColor = TextBright, FlatStyle = FlatStyle.Flat, Size = new Size(26, 24), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand, UseVisualStyleBackColor = false, Location = new Point(2, 2) };
            btnZoomOut.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            _zoomBox = new TextBox { BackColor = Elevated, ForeColor = TextBright, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9F), TextAlign = HorizontalAlignment.Center, Size = new Size(48, 22), Location = new Point(30, 3), Text = "100%" };
            var btnZoomIn = new Button { Text = "+", BackColor = Elevated, ForeColor = TextBright, FlatStyle = FlatStyle.Flat, Size = new Size(26, 24), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand, UseVisualStyleBackColor = false, Location = new Point(80, 2) };
            btnZoomIn.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            btnZoomOut.Click += (s, e) => SetZoom(_zoom - ZoomStep);
            btnZoomIn.Click += (s, e) => SetZoom(_zoom + ZoomStep);
            _zoomBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Return) return;
                string t = _zoomBox.Text.Replace("%", "").Trim();
                if (float.TryParse(t, out float pct)) SetZoom(pct / 100f);
                e.Handled = e.SuppressKeyPress = true;
            };
            _zoomBox.Leave += (s, e) =>
            {
                string t = _zoomBox.Text.Replace("%", "").Trim();
                if (float.TryParse(t, out float pct)) SetZoom(pct / 100f);
                else _zoomBox.Text = $"{(int)Math.Round(_zoom * 100)}%";
            };
            zoomBar.Controls.Add(btnZoomOut);
            zoomBar.Controls.Add(_zoomBox);
            zoomBar.Controls.Add(btnZoomIn);
            zoomBar.Width = 110;
            _canvasPanel.Controls.Add(zoomBar);
            _canvasPanel.Resize += (s, e) => PositionZoomBar(zoomBar);
            _canvasPanel.MouseWheel += Canvas_MouseWheel;
            PositionZoomBar(zoomBar);

            _splitterR = new Panel { BackColor = Color.FromArgb(55, 55, 85), Width = SplitterW, Cursor = Cursors.VSplit };
            _splitterR.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            _splitterR.MouseDown += Splitter_MouseDown;
            _splitterR.MouseMove += Splitter_MouseMove;
            _splitterR.MouseUp += Splitter_MouseUp;
            Controls.Add(_splitterR);
            Controls.Add(new Label { Text = "RULE OUTPUT", Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = Indigo, AutoSize = true });
            _previewBox = new RichTextBox { BackColor = Color.FromArgb(22, 22, 36), ForeColor = TextBright, Font = new Font("Consolas", 9.5F), ReadOnly = true, BorderStyle = BorderStyle.None, ScrollBars = RichTextBoxScrollBars.Vertical };
            _previewBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(_previewBox);

            var bar = new Panel { BackColor = Surface, Dock = DockStyle.Bottom, Height = 52 };
            var btnClear = MakeBtn("Clear Canvas", Color.FromArgb(239, 68, 68));
            var btnSave = MakeBtn("Save Rule", Indigo);
            var btnCancel = MakeBtn("Cancel", Elevated);
            btnClear.Click += (s, e) => { _canvas.Clear(); RefreshCanvas(); RefreshPreview(); };
            btnSave.Click += (s, e) => { _result = BuildRuleString(); DialogResult = DialogResult.OK; Close(); };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            bar.Controls.Add(btnClear); bar.Controls.Add(btnSave); bar.Controls.Add(btnCancel);
            Controls.Add(bar);

            SizeChanged += (s, e) => DoLayout();
            DoLayout();
        }

        private void DoLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            const int barH = 52, topY = 68;
            _palW = Math.Max(PanelMinW, Math.Min(_palW, w - PanelMinW * 2 - SplitterW * 2));
            _preW = Math.Max(PanelMinW, Math.Min(_preW, w - _palW - PanelMinW - SplitterW * 2));
            int midW = w - _palW - SplitterW - _preW - SplitterW;

            var palScroll = Controls.OfType<Panel>().FirstOrDefault(p => p.Controls.Contains(_palettePanel));
            if (palScroll != null) { palScroll.Location = new Point(0, topY); palScroll.Size = new Size(_palW, h - topY - barH); }

            if (_splitterL != null) { _splitterL.Location = new Point(_palW, topY); _splitterL.Size = new Size(SplitterW, h - topY - barH); }

            _canvasPanel.Location = new Point(_palW + SplitterW, topY);
            _canvasPanel.Size = new Size(midW, h - topY - barH);

            if (_splitterR != null) { _splitterR.Location = new Point(_palW + SplitterW + midW, topY); _splitterR.Size = new Size(SplitterW, h - topY - barH); }

            var lbl = Controls.OfType<Label>().FirstOrDefault(l => l.Text == "RULE OUTPUT");
            if (lbl != null) lbl.Location = new Point(_palW + SplitterW + midW + SplitterW + 8, topY);
            _previewBox.Location = new Point(_palW + SplitterW + midW + SplitterW, topY + 20);
            _previewBox.Size = new Size(_preW, h - topY - 20 - barH);

            var bar = Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Bottom);
            if (bar != null) { int bx = w - 16; foreach (var b in bar.Controls.OfType<Button>()) { bx -= b.Width + 8; b.Location = new Point(bx, 9); } }
        }

        // ── Splitter drag handlers ────────────────────────────────────────────
        private void Splitter_MouseDown(object? s, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _draggingL = (s == _splitterL);
            _draggingR = (s == _splitterR);
            _dragStartX = Control.MousePosition.X;
            _dragStartPalW = _palW;
            _dragStartPreW = _preW;
            if (s is Panel p1) p1.Capture = true;
        }

        private void Splitter_MouseMove(object? s, MouseEventArgs e)
        {
            if (!_draggingL && !_draggingR) return;
            int dx = Control.MousePosition.X - _dragStartX;
            int w = ClientSize.Width;
            if (_draggingL)
                _palW = Math.Max(PanelMinW, Math.Min(_dragStartPalW + dx, w - PanelMinW * 2 - SplitterW * 2));
            else
                _preW = Math.Max(PanelMinW, Math.Min(_dragStartPreW - dx, w - _palW - PanelMinW - SplitterW * 2));
            DoLayout();
            Invalidate(true);
        }

        private void Splitter_MouseUp(object? s, MouseEventArgs e)
        {
            _draggingL = false; _draggingR = false;
            if (s is Panel p2) p2.Capture = false;
        }

        // ── Zoom helpers ─────────────────────────────────────────────────────
        private void Canvas_MouseWheel(object? s, MouseEventArgs e)
        {
            if (ModifierKeys.HasFlag(Keys.Control))
            {
                float before = _zoom;
                SetZoom(_zoom + (e.Delta > 0 ? ZoomStep : -ZoomStep));
                float ratio = _zoom / before;
                _panOffset = new PointF(
                    (e.X / before) - (e.X / _zoom) + _panOffset.X * ratio,
                    (e.Y / before) - (e.Y / _zoom) + _panOffset.Y * ratio);
                _canvasPanel.Invalidate();
            }
            else
            {
                float delta = (e.Delta / 120f) * 40f / _zoom;
                if (ModifierKeys.HasFlag(Keys.Shift))
                    _panOffset = new PointF(_panOffset.X + delta, _panOffset.Y);
                else
                    _panOffset = new PointF(_panOffset.X, _panOffset.Y + delta);
                _canvasPanel.Invalidate();
            }
        }

        private void SetZoom(float z)
        {
            _zoom = Math.Max(ZoomMin, Math.Min(ZoomMax, z));
            _zoomBox.Text = $"{(int)Math.Round(_zoom * 100)}%";
            _canvasPanel.Invalidate();
        }

        private static void PositionZoomBar(Panel bar)
        {
            var canvas = bar.Parent;
            if (canvas == null) return;
            bar.Location = new Point(canvas.Width - bar.Width - 8, 6);
        }

        private static Button MakeBtn(string text, Color color)
        {
            var b = new Button { Text = text, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F), Size = new Size(130, 34), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            b.FlatAppearance.BorderColor = color;
            return b;
        }

        // ══════════════════════════════════════════════════════════════════════
        // PALETTE
        // ══════════════════════════════════════════════════════════════════════
        private void BuildPalette()
        {
            _palettePanel.Controls.Clear();
            int y = 8; BlockCategory? last = null;
            foreach (var def in Palette)
            {
                if (def.Category != last)
                {
                    _palettePanel.Controls.Add(new Label { Text = def.Category.ToString().ToUpper(), Font = new Font("Segoe UI", 7F, FontStyle.Bold), ForeColor = Indigo, Location = new Point(8, y), AutoSize = true });
                    y += 18; last = def.Category;
                }
                var tile = new PaletteBlock(def) { Location = new Point(4, y) };
                tile.MouseDown += (s, e) => { if (s is PaletteBlock t) DoDragDrop(CreateInstance(t.Def, new Point(30, 30)), DragDropEffects.Copy); };
                _palettePanel.Controls.Add(tile);
                y += tile.Height + 4;
            }
        }

        private class PaletteBlock : Panel
        {
            public BlockDef Def { get; }
            public PaletteBlock(BlockDef def)
            {
                Def = def; Size = new Size(190, 34); BackColor = def.BlockColor; Cursor = Cursors.Hand;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
                UpdateStyles();
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.None;
                using (var b = new SolidBrush(Def.BlockColor)) g.FillRectangle(b, 0, 0, Width, Height);
                using (var b = new SolidBrush(DarkenColor(Def.BlockColor, 40))) g.FillRectangle(b, 0, 0, 5, Height);
                using (var b = new SolidBrush(DarkenColor(Def.BlockColor, 55))) { g.FillRectangle(b, 14, 0, 16, 4); g.FillRectangle(b, 14, Height - 4, 16, 4); }
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(40, 255, 255, 255), 1)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
                using var f = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                using var br = new SolidBrush(Color.White);
                g.DrawString(Def.Label, f, br, new PointF(10, 6));
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // CANVAS DRAG & DROP
        // ══════════════════════════════════════════════════════════════════════
        private void Canvas_DragDrop(object? s, DragEventArgs e)
        {
            if (e.Data?.GetData(typeof(BlockInstance)) is not BlockInstance inst) return;
            var dp = _canvasPanel.PointToClient(new Point(e.X, e.Y));
            inst.Location = ToLogical(dp);
            _canvas.Add(inst);
            RefreshCanvas(); RefreshPreview();
        }

        // ══════════════════════════════════════════════════════════════════════
        // CANVAS MOUSE
        // ══════════════════════════════════════════════════════════════════════
        private Point ToLogical(Point p) => new Point(
            (int)((p.X / _zoom) - _panOffset.X),
            (int)((p.Y / _zoom) - _panOffset.Y));

        private Rectangle LogicalToScreen(Rectangle r) => new Rectangle(
            (int)((r.X + _panOffset.X) * _zoom) - 2,
            (int)((r.Y + _panOffset.Y) * _zoom) - 2,
            (int)(r.Width * _zoom) + 6,
            (int)(r.Height * _zoom) + 6);

        private void Canvas_MouseDown(object? s, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                _panning = true; _panStart = e.Location; _panOffsetStart = _panOffset;
                _canvasPanel.Cursor = Cursors.SizeAll;
                return;
            }
            var lp = ToLogical(e.Location);
            if (e.Button == MouseButtons.Right) { HandleRightClick(e); return; }
            if (e.Button != MouseButtons.Left) return;
            for (int i = _canvas.Count - 1; i >= 0; i--)
            {
                var inst = _canvas[i];
                if (!new Rectangle(inst.Location, new Size(inst.Width, inst.Height)).Contains(lp)) continue;
                if (e.Clicks == 2) { EditBlock(inst); return; }
                _dragging = inst;
                _dragMoved = false;
                _dragOffset = new Point(lp.X - inst.Location.X, lp.Y - inst.Location.Y);
                _canvas.RemoveAt(i); _canvas.Add(_dragging);
                return;
            }
            _panning = true; _panStart = e.Location; _panOffsetStart = _panOffset;
            _canvasPanel.Cursor = Cursors.SizeAll;
        }

        private void Canvas_MouseMove(object? s, MouseEventArgs e)
        {
            if (_panning)
            {
                float dx = (e.Location.X - _panStart.X) / _zoom;
                float dy = (e.Location.Y - _panStart.Y) / _zoom;
                _panOffset = new PointF(_panOffsetStart.X + dx, _panOffsetStart.Y + dy);
                _canvasPanel.Invalidate();
                return;
            }
            if (_dragging == null) return;
            var lp = ToLogical(e.Location);
            if (!_dragMoved) { _dragMoved = true; _dragging.ConnectedTo = null; }
            var prev = _dragging.Location;
            _dragging.Location = new Point(lp.X - _dragOffset.X, lp.Y - _dragOffset.Y);
            MoveChainOf(_dragging, _dragging.Location.X - prev.X, _dragging.Location.Y - prev.Y);

            _snapTarget = null;
            bool isRightSnapper = _dragging.Def.SnapSide == ConnectSide.Right;
            foreach (var other in _canvas)
            {
                if (other == _dragging || IsDescendantOf(other, _dragging)) continue;
                if (isRightSnapper)
                {
                    bool otherAcceptsRight = other.Def.Id == "if" || other.Def.Id == "and";
                    if (!otherAcceptsRight) continue;
                    if (_canvas.Any(b => b.ConnectedTo == other && b.Side == ConnectSide.Right)) continue;
                    var snapPoint = new Point(other.Location.X + other.Width, other.Location.Y + other.Height / 2);
                    var dragPoint = new Point(_dragging.Location.X, _dragging.Location.Y + _dragging.Height / 2);
                    if (Math.Abs(dragPoint.X - snapPoint.X) < SnapDistance && Math.Abs(dragPoint.Y - snapPoint.Y) < SnapDistance)
                    { _snapTarget = other; _snapSide = ConnectSide.Right; break; }
                }
                else
                {
                    if (_dragging.Def.Category == BlockCategory.Control && other.Def.Category == BlockCategory.Control) continue;
                    var snapPoint = new Point(other.Location.X + 14, other.Location.Y + other.Height);
                    var dragPoint = new Point(_dragging.Location.X + 14, _dragging.Location.Y);
                    if (Math.Abs(dragPoint.X - snapPoint.X) < SnapDistance && Math.Abs(dragPoint.Y - snapPoint.Y) < SnapDistance)
                    { _snapTarget = other; _snapSide = ConnectSide.Bottom; break; }
                }
            }
            _canvasPanel.Invalidate();
        }

        private void Canvas_MouseUp(object? s, MouseEventArgs e)
        {
            if (_panning && (e.Button == MouseButtons.Middle || e.Button == MouseButtons.Left))
            { _panning = false; _canvasPanel.Cursor = Cursors.Default; return; }
            if (_dragging == null) return;
            if (!_dragMoved) { _dragging = null; return; }
            if (_snapTarget != null)
            {
                _dragging.ConnectedTo = _snapTarget;
                _dragging.Side = _snapSide;
                if (_snapSide == ConnectSide.Right)
                    _dragging.Location = new Point(_snapTarget.Location.X + _snapTarget.Width + BlockGap, _snapTarget.Location.Y);
                else
                {
                    bool intoIndented = _snapTarget.Def.Id == "if" || _snapTarget.Def.Id == "every";
                    _dragging.Location = new Point(
                        intoIndented ? _snapTarget.Location.X + CIndent : _snapTarget.Location.X,
                        _snapTarget.Location.Y + _snapTarget.Height + CChildGap);
                }
                _snapTarget = null;
            }
            RechainOf(_dragging);
            _dragging = null;
            RefreshCanvas(); RefreshPreview();
        }

        private void HandleRightClick(MouseEventArgs e)
        {
            var lp = ToLogical(e.Location);
            for (int i = _canvas.Count - 1; i >= 0; i--)
            {
                var inst = _canvas[i];
                if (!new Rectangle(inst.Location, new Size(inst.Width, inst.Height)).Contains(lp)) continue;
                var menu = new ContextMenuStrip();
                menu.Items.Add("Edit block", null, (_, _) => EditBlock(inst));
                menu.Items.Add("Remove block", null, (_, _) =>
                {
                    foreach (var b in _canvas) if (b.ConnectedTo == inst) b.ConnectedTo = null;
                    _canvas.Remove(inst); RefreshCanvas(); RefreshPreview();
                });
                menu.Show(_canvasPanel, e.Location);
                return;
            }
        }

        // ── Chain helpers ─────────────────────────────────────────────────────
        private void MoveChainOf(BlockInstance root, int dx, int dy)
        {
            foreach (var b in _canvas)
            {
                if (b.ConnectedTo != root) continue;
                b.Location = new Point(b.Location.X + dx, b.Location.Y + dy);
                MoveChainOf(b, dx, dy);
            }
        }

        private void RechainOf(BlockInstance root)
        {
            var bottomChildren = _canvas
                .Where(b => b.ConnectedTo == root && b.Side == ConnectSide.Bottom)
                .OrderBy(b => b.Location.Y)
                .ToList();
            bool isIfRoot = root.Def.Id == "if" || root.Def.Id == "every";
            int childX = isIfRoot ? root.Location.X + CIndent : root.Location.X;
            int childY = root.Location.Y + root.Height + CChildGap;
            foreach (var b in bottomChildren)
            {
                b.Location = new Point(childX, childY);
                RechainOf(b);
                childY = GetChainBottomY(b) + CChildGap;
            }
            foreach (var b in _canvas.Where(b => b.ConnectedTo == root && b.Side == ConnectSide.Right))
            {
                b.Location = new Point(root.Location.X + root.Width + BlockGap, root.Location.Y);
                RechainOf(b);
            }
        }

        private int GetChainBottomY(BlockInstance root)
        {
            int bottom = root.Location.Y + root.Height;
            foreach (var b in _canvas)
                if (b.ConnectedTo == root)
                    bottom = Math.Max(bottom, GetChainBottomY(b));
            return bottom;
        }

        private Rectangle GetChainBounds(BlockInstance root)
        {
            int x1 = root.Location.X, y1 = root.Location.Y, x2 = x1 + root.Width, y2 = y1 + root.Height;
            foreach (var b in _canvas)
                if (IsDescendantOf(b, root)) { x1 = Math.Min(x1, b.Location.X); y1 = Math.Min(y1, b.Location.Y); x2 = Math.Max(x2, b.Location.X + b.Width); y2 = Math.Max(y2, b.Location.Y + b.Height); }
            return new Rectangle(x1 - 4, y1 - 8, x2 - x1 + 12, y2 - y1 + 16);
        }

        private bool IsDescendantOf(BlockInstance block, BlockInstance ancestor)
        {
            var cur = block.ConnectedTo;
            while (cur != null) { if (cur == ancestor) return true; cur = cur.ConnectedTo; }
            return false;
        }

        // ══════════════════════════════════════════════════════════════════════
        // PAINT
        // ══════════════════════════════════════════════════════════════════════
        private void Canvas_Paint(object? s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.ScaleTransform(_zoom, _zoom);
            g.TranslateTransform(_panOffset.X, _panOffset.Y);

            using var dot = new SolidBrush(Color.FromArgb(25, 255, 255, 255));
            int gridW = (int)(_canvasPanel.Width / _zoom) + 24;
            int gridH = (int)(_canvasPanel.Height / _zoom) + 24;
            for (int x = 0; x < gridW; x += 24)
                for (int y = 0; y < gridH; y += 24)
                    g.FillRectangle(dot, x, y, 2, 2);

            if (_snapTarget != null)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var sp = new Pen(Color.FromArgb(180, 255, 220, 0), 2) { DashStyle = DashStyle.Dash };
                g.DrawRectangle(sp, _snapTarget.Location.X - 2, _snapTarget.Location.Y - 2, _snapTarget.Width + 4, _snapTarget.Height + 4);
                if (_snapSide == ConnectSide.Right)
                {
                    int ax = _snapTarget.Location.X + _snapTarget.Width + 2, ay = _snapTarget.Location.Y + _snapTarget.Height / 2 - 6;
                    using var sb2 = new SolidBrush(Color.FromArgb(200, 255, 220, 0));
                    g.FillPolygon(sb2, new[] { new Point(ax, ay), new Point(ax, ay + 12), new Point(ax + 10, ay + 6) });
                }
                else
                {
                    int ax = _snapTarget.Location.X + 20, ay = _snapTarget.Location.Y + _snapTarget.Height + 2;
                    using var sb2 = new SolidBrush(Color.FromArgb(200, 255, 220, 0));
                    g.FillPolygon(sb2, new[] { new Point(ax, ay), new Point(ax + 12, ay), new Point(ax + 6, ay + 8) });
                }
                g.SmoothingMode = SmoothingMode.None;
            }

            foreach (var b in _canvas)
            {
                if (b.ConnectedTo == null) continue;
                if (b.Side == ConnectSide.Right) continue;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var cp = new Pen(Color.FromArgb(100, 255, 255, 255), 1) { DashStyle = DashStyle.Dot };
                g.DrawLine(cp, b.ConnectedTo.Location.X + 24, b.ConnectedTo.Location.Y + b.ConnectedTo.Height, b.Location.X + 24, b.Location.Y);
                g.SmoothingMode = SmoothingMode.None;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var root in _canvas.Where(b => b.Def.Id == "if"))
                DrawGroupHug(g, root);
            foreach (var root in _canvas.Where(b => b.Def.Id == "every"))
                DrawEveryHug(g, root);
            g.SmoothingMode = SmoothingMode.None;

            foreach (var inst in _canvas.Where(b => b != _dragging).OrderBy(b => b.Location.Y))
                DrawBlock(g, inst);
            if (_dragging != null) DrawBlock(g, _dragging);
        }

        private void DrawGroupHug(Graphics g, BlockInstance ifRoot)
        {
            var rightChain = new List<BlockInstance>();
            var cur = _canvas.FirstOrDefault(b => b.ConnectedTo == ifRoot && b.Side == ConnectSide.Right);
            while (cur != null)
            {
                rightChain.Add(cur);
                cur = _canvas.FirstOrDefault(b => b.ConnectedTo == cur && b.Side == ConnectSide.Right);
            }

            var descendants = _canvas
                .Where(b => b != ifRoot && IsBottomDescendantOf(b, ifRoot))
                .ToList();

            if (rightChain.Count == 0 && descendants.Count == 0) return;

            Color blockColor = ifRoot.Def.BlockColor;
            int headerX = ifRoot.Location.X, headerY = ifRoot.Location.Y, headerH = ifRoot.Height;
            int headerRight = rightChain.Count > 0
                ? rightChain.Last().Location.X + rightChain.Last().Width
                : ifRoot.Location.X + ifRoot.Width;
            int headerW = headerRight - headerX;
            int childTop = headerY + headerH + CChildGap;
            int childBottom = descendants.Count > 0 ? descendants.Max(b => b.Location.Y + b.Height) + CChildGap : childTop + 20;
            int childRight = descendants.Count > 0 ? descendants.Max(b => b.Location.X + b.Width) : headerX + headerW;
            int innerW = Math.Max(headerW, childRight - headerX + 8);
            int sideW = CIndent, botH = CBottomH, r = 8;

            using (var fill = new SolidBrush(Color.FromArgb(28, blockColor.R, blockColor.G, blockColor.B)))
            {
                var path = BuildCPath(headerX, headerY, headerW, headerH, childTop, childBottom, innerW, sideW, botH, r);
                g.FillPath(fill, path);
            }
            using (var glow = new Pen(Color.FromArgb(38, blockColor.R, blockColor.G, blockColor.B), 5f))
            {
                var path = BuildCPath(headerX - 1, headerY - 1, headerW + 2, headerH + 2, childTop, childBottom, innerW + 2, sideW, botH, r + 2);
                g.DrawPath(glow, path);
            }
            using (var border = new Pen(Color.FromArgb(160, blockColor.R, blockColor.G, blockColor.B), 1.5f))
            {
                var path = BuildCPath(headerX, headerY, headerW, headerH, childTop, childBottom, innerW, sideW, botH, r);
                g.DrawPath(border, path);
            }
            if (descendants.Count > 0)
            {
                using var indentPen = new Pen(Color.FromArgb(70, blockColor.R, blockColor.G, blockColor.B), 2f);
                int lx = headerX + sideW - 1;
                g.DrawLine(indentPen, lx, childTop, lx, childBottom);
            }
        }

        // Draws a smaller C-shape around an EVERY block and its action children
        private void DrawEveryHug(Graphics g, BlockInstance everyRoot)
        {
            var descendants = _canvas
                .Where(b => b != everyRoot && IsDirectBottomDescendantChain(b, everyRoot))
                .ToList();

            if (descendants.Count == 0) return;

            Color blockColor = everyRoot.Def.BlockColor;
            int headerX = everyRoot.Location.X;
            int headerY = everyRoot.Location.Y;
            int headerH = everyRoot.Height;
            int headerW = everyRoot.Width;

            int childTop = headerY + headerH + CChildGap;
            int childBottom = descendants.Max(b => b.Location.Y + b.Height) + CChildGap;
            int childRight = descendants.Max(b => b.Location.X + b.Width);
            int innerW = Math.Max(headerW, childRight - headerX + 8);
            int sideW = CIndent, botH = CBottomH, r = 6;

            using (var fill = new SolidBrush(Color.FromArgb(22, blockColor.R, blockColor.G, blockColor.B)))
            {
                var path = BuildCPath(headerX, headerY, headerW, headerH, childTop, childBottom, innerW, sideW, botH, r);
                g.FillPath(fill, path);
            }
            using (var glow = new Pen(Color.FromArgb(30, blockColor.R, blockColor.G, blockColor.B), 4f))
            {
                var path = BuildCPath(headerX - 1, headerY - 1, headerW + 2, headerH + 2, childTop, childBottom, innerW + 2, sideW, botH, r + 1);
                g.DrawPath(glow, path);
            }
            using (var border = new Pen(Color.FromArgb(140, blockColor.R, blockColor.G, blockColor.B), 1.5f))
            {
                var path = BuildCPath(headerX, headerY, headerW, headerH, childTop, childBottom, innerW, sideW, botH, r);
                g.DrawPath(border, path);
            }
            using var indentPen = new Pen(Color.FromArgb(60, blockColor.R, blockColor.G, blockColor.B), 2f);
            g.DrawLine(indentPen, headerX + sideW - 1, childTop, headerX + sideW - 1, childBottom);
        }

        // Returns true if block is a direct bottom-chain descendant of ancestor
        // (stops if a non-action/non-every block is encountered)
        private bool IsDirectBottomDescendantChain(BlockInstance block, BlockInstance ancestor)
        {
            var cur = block;
            while (cur.ConnectedTo != null)
            {
                if (cur.Side != ConnectSide.Bottom) return false;
                if (cur.ConnectedTo == ancestor) return true;
                // Only traverse through action blocks — stop at EVERY or IF boundaries
                if (cur.ConnectedTo.Def.Id != "every" && cur.ConnectedTo.Def.Category != BlockCategory.Action) return false;
                cur = cur.ConnectedTo;
            }
            return false;
        }

        private bool IsBottomDescendantOf(BlockInstance block, BlockInstance ancestor)
        {
            var cur = block;
            while (cur.ConnectedTo != null)
            {
                if (cur.Side != ConnectSide.Bottom) return false;
                if (cur.ConnectedTo == ancestor) return true;
                cur = cur.ConnectedTo;
            }
            return false;
        }

        private static System.Drawing.Drawing2D.GraphicsPath BuildCPath(
            int hx, int hy, int hw, int hh, int childTop, int childBottom,
            int innerW, int sideW, int botH, int r)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int right = hx + innerW;
            int botTop = childBottom;
            int botBot = childBottom + botH;
            int notchX = hx + sideW;
            p.AddArc(hx, hy, r * 2, r * 2, 180, 90);
            p.AddArc(hx + hw - r * 2, hy, r * 2, r * 2, 270, 90);
            p.AddLine(hx + hw, hy + hh, right, hy + hh);
            p.AddLine(right, hy + hh, right, botTop);
            p.AddArc(right - r * 2, botTop, r * 2, r * 2, 0, 90);
            p.AddLine(right - r, botTop + r, notchX + r, botTop + r);
            p.AddArc(notchX, botTop, r * 2, r * 2, 270, -90);
            p.AddLine(notchX, botTop + r, notchX, botBot - r);
            p.AddArc(hx, botBot - r * 2, r * 2, r * 2, 0, 90);
            p.AddLine(hx + r, botBot, hx, botBot);
            p.AddLine(hx, botBot, hx, hy + r);
            p.CloseFigure();
            return p;
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(int x, int y, int w, int h, int r)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(x, y, r * 2, r * 2, 180, 90);
            path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
            path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DrawBlock(Graphics g, BlockInstance inst)
        {
            int x = inst.Location.X, y = inst.Location.Y, w = inst.Width, h = inst.Height;
            if (w <= 0 || h <= 0) return;
            g.SmoothingMode = SmoothingMode.None;

            using (var b = new SolidBrush(inst.Def.BlockColor)) g.FillRectangle(b, x, y, w, h);
            using (var b = new SolidBrush(DarkenColor(inst.Def.BlockColor, 40))) g.FillRectangle(b, x, y, 6, h);
            using (var b = new SolidBrush(DarkenColor(inst.Def.BlockColor, 55)))
            { g.FillRectangle(b, x + 16, y, 18, 5); g.FillRectangle(b, x + 16, y + h - 5, 18, 5); }

            bool acceptsRight = inst.Def.Id == "if" || inst.Def.Id == "and" || inst.Def.Id == "or";
            if (acceptsRight)
            {
                using var peg = new SolidBrush(DarkenColor(inst.Def.BlockColor, 55));
                g.FillRectangle(peg, x + w - 4, y + h / 2 - 8, 5, 16);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var lblFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            using var slotFont = new Font("Segoe UI", 9F);
            using var white = new SolidBrush(Color.White);

            int labelW = (int)g.MeasureString(inst.Def.Label, lblFont).Width;
            int sx = x + 12 + labelW + 6;

            for (int i = 0; i < inst.Def.SlotDefs.Length; i++)
            {
                string val = GetValue(inst, i);
                int sw = CalcSlotWidth(g, inst.Def.SlotDefs[i], val, slotFont);
                using (var b = new SolidBrush(DarkenColor(inst.Def.BlockColor, 60))) g.FillRectangle(b, sx, y + 7, sw, h - 14);
                using (var p = new Pen(Color.FromArgb(60, 255, 255, 255), 1)) g.DrawRectangle(p, sx, y + 7, sw - 1, h - 15);
                if (inst.Def.SlotDefs[i].Type != SlotType.Text)
                {
                    using var arrowBrush = new SolidBrush(Color.FromArgb(160, 255, 255, 255));
                    g.FillPolygon(arrowBrush, new[] { new Point(sx + sw - 14, y + 17), new Point(sx + sw - 6, y + 17), new Point(sx + sw - 10, y + 24) });
                }
                sx += sw + 8;
            }

            using (var p = new Pen(Color.FromArgb(40, 255, 255, 255), 1)) g.DrawRectangle(p, x, y, w - 1, h - 1);
            g.DrawString(inst.Def.Label, lblFont, white, new PointF(x + 12, y + 13));

            sx = x + 12 + labelW + 6;
            for (int i = 0; i < inst.Def.SlotDefs.Length; i++)
            {
                string val = GetValue(inst, i);
                int sw = CalcSlotWidth(g, inst.Def.SlotDefs[i], val, slotFont);
                string display = GetDisplayValue(inst, i);
                display = display.Length > 38 ? display[..36] + "…" : display;
                g.DrawString(display, slotFont, white, new PointF(sx + 6, y + 14));
                sx += sw + 8;
            }

            using var xf = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var xb = new SolidBrush(Color.FromArgb(130, 255, 255, 255));
            g.DrawString("×", xf, xb, new PointF(x + w - 14, y + 3));
        }

        private static string GetValue(BlockInstance inst, int i)
            => i < inst.Values.Length ? inst.Values[i]
             : i < inst.Def.Defaults.Length ? inst.Def.Defaults[i]
             : "...";

        private static string GetDisplayValue(BlockInstance inst, int i)
        {
            string template = GetValue(inst, i);
            if (inst.Def.SlotDefs[i].Type == SlotType.Text) return template;
            int extraIdx = inst.Def.SlotDefs.Length + i;
            if (extraIdx >= inst.Values.Length) return template;
            string arg = inst.Values[extraIdx];
            if (string.IsNullOrWhiteSpace(arg)) return template;
            return EmbedArg(template, arg);
        }

        private static int CalcSlotWidth(Graphics g, SlotDef slot, string val, Font f)
        {
            if (slot.Type == SlotType.Text) return Math.Max(160, (int)g.MeasureString(val, f).Width + 24);
            int maxW = slot.Options.Max(o => (int)g.MeasureString(o, f).Width);
            return maxW + 48;
        }

        private static Color DarkenColor(Color c, int a) =>
            Color.FromArgb(c.A, Math.Max(0, c.R - a), Math.Max(0, c.G - a), Math.Max(0, c.B - a));

        // ══════════════════════════════════════════════════════════════════════
        // EDIT DIALOG
        // ══════════════════════════════════════════════════════════════════════
        private void EditBlock(BlockInstance inst)
        {
            if (inst.Def.SlotDefs.Length == 0)
            {
                if (MessageBox.Show($"Remove \"{inst.Def.Label}\"?", "Remove",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                { _canvas.Remove(inst); RefreshCanvas(); RefreshPreview(); }
                return;
            }

            static bool NeedsArg(string val) =>
                val.Contains("(ProcessName)") || val.Contains("(Seconds)") ||
                val.Contains("== \"Site\"") || val.Contains("(message)") ||
                val.Contains("(Message)") || val.Contains("ShowMessage");
            static bool NeedsProcessPick(string val) => val.Contains("(ProcessName)");

            const int slotLblH = 18, controlH = 30, argLblH = 18, argBoxH = 30;
            const int pickLblH = 18, pickBoxH = 30, gap = 10, padL = 16, dlgW = 500;

            using var dlg = new Form
            {
                Text = $"Edit: {inst.Def.Label}",
                BackColor = Surface,
                ClientSize = new Size(dlgW, 100),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                MinimumSize = Size.Empty,
                AutoScaleMode = AutoScaleMode.None,
            };

            var mainControls = new List<Control>();
            var argLabels = new List<Label?>();
            var argBoxes = new List<TextBox?>();
            var pickLabels = new List<Label?>();
            var pickCombos = new List<ComboBox?>();
            var slotHeaders = new List<Label>();

            var ok = new Button { Text = "OK", BackColor = Indigo, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(80, 30), DialogResult = DialogResult.OK, UseVisualStyleBackColor = false };
            var cancel = new Button { Text = "Cancel", BackColor = Elevated, ForeColor = TextBright, FlatStyle = FlatStyle.Flat, Size = new Size(78, 30), DialogResult = DialogResult.Cancel, UseVisualStyleBackColor = false };
            var del = new Button { Text = "Remove", BackColor = Color.FromArgb(180, 40, 40), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(80, 30), UseVisualStyleBackColor = false };
            ok.FlatAppearance.BorderColor = Indigo;
            cancel.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            del.FlatAppearance.BorderColor = Color.FromArgb(180, 40, 40);
            del.Click += (_, _) => { dlg.Tag = "delete"; dlg.Close(); };
            dlg.Controls.Add(ok); dlg.Controls.Add(cancel); dlg.Controls.Add(del);
            dlg.AcceptButton = ok;

            for (int i = 0; i < inst.Def.SlotDefs.Length; i++)
            {
                int ii = i;
                var slot = inst.Def.SlotDefs[i];

                var slotHdr = new Label { Text = slot.Label, ForeColor = Color.FromArgb(148, 163, 184), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(padL, 0), AutoSize = true };
                dlg.Controls.Add(slotHdr);
                slotHeaders.Add(slotHdr);

                if (slot.Type != SlotType.Text)
                {
                    var cb = new ComboBox { BackColor = Elevated, ForeColor = TextBright, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Location = new Point(padL, 0), Size = new Size(dlgW - padL * 2, 28) };
                    cb.Items.AddRange(slot.Options);
                    string curVal = GetValue(inst, ii);
                    int idx = Array.IndexOf(slot.Options, curVal);
                    cb.SelectedIndex = idx >= 0 ? idx : 0;
                    dlg.Controls.Add(cb);
                    mainControls.Add(cb);

                    int extraIdx = inst.Def.SlotDefs.Length + ii;
                    string savedArg = extraIdx < inst.Values.Length ? inst.Values[extraIdx] : "";

                    var argLbl = new Label { ForeColor = Color.FromArgb(148, 163, 184), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(padL, 0), AutoSize = true, Visible = false };
                    var argTb = new TextBox { BackColor = Elevated, ForeColor = TextBright, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), Location = new Point(padL, 0), Size = new Size(dlgW - padL * 2, 28), Text = savedArg, Visible = false };
                    dlg.Controls.Add(argLbl); dlg.Controls.Add(argTb);
                    argLabels.Add(argLbl); argBoxes.Add(argTb);

                    var pickLbl = new Label { Text = "Recorded processes:", ForeColor = Color.FromArgb(148, 163, 184), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(padL, 0), AutoSize = true, Visible = false };
                    var pickCb = new ComboBox { BackColor = Elevated, ForeColor = TextBright, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Location = new Point(padL, 0), Size = new Size(dlgW - padL * 2, 28), Visible = false };
                    pickCb.Items.Add(KnownProcesses.Count > 0 ? "— pick a recorded process —" : "— load Processes tab first —");
                    foreach (var proc in KnownProcesses.Distinct().OrderBy(p => p).Where(p => !p.Equals("Agent", StringComparison.OrdinalIgnoreCase)))
                        pickCb.Items.Add(proc);
                    pickCb.SelectedIndex = 0;
                    pickCb.SelectedIndexChanged += (_, _) => { if (pickCb.SelectedIndex > 0) argTb.Text = pickCb.SelectedItem?.ToString() ?? ""; };
                    dlg.Controls.Add(pickLbl); dlg.Controls.Add(pickCb);
                    pickLabels.Add(pickLbl); pickCombos.Add(pickCb);
                }
                else
                {
                    var tb = new TextBox { BackColor = Elevated, ForeColor = TextBright, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), Location = new Point(padL, 0), Size = new Size(dlgW - padL * 2, 28), Text = GetValue(inst, ii) };
                    dlg.Controls.Add(tb);
                    mainControls.Add(tb);
                    argLabels.Add(null); argBoxes.Add(null);
                    pickLabels.Add(null); pickCombos.Add(null);
                }
            }

            void RelayoutDialog()
            {
                int y = gap;
                for (int i = 0; i < inst.Def.SlotDefs.Length; i++)
                {
                    slotHeaders[i].Location = new Point(padL, y); y += slotLblH;
                    mainControls[i].Location = new Point(padL, y); y += controlH + gap;
                    if (argBoxes[i] != null)
                    {
                        if (argBoxes[i]!.Visible) { argLabels[i]!.Location = new Point(padL, y); y += argLblH; argBoxes[i]!.Location = new Point(padL, y); y += argBoxH + gap; }
                        if (pickCombos[i]!.Visible) { pickLabels[i]!.Location = new Point(padL, y); y += pickLblH; pickCombos[i]!.Location = new Point(padL, y); y += pickBoxH + gap; }
                    }
                }
                int btnY = y;
                del.Location = new Point(padL, btnY);
                ok.Location = new Point(dlgW - padL - cancel.Width - 8 - ok.Width, btnY);
                cancel.Location = new Point(dlgW - padL - cancel.Width, btnY);
                dlg.ClientSize = new Size(dlgW, btnY + 30 + 16);
            }

            var argVisible = new bool[argBoxes.Count];

            for (int i = 0; i < inst.Def.SlotDefs.Length; i++)
            {
                if (inst.Def.SlotDefs[i].Type == SlotType.Text) continue;
                var cb2 = (ComboBox)mainControls[i];
                var argLbl2 = argLabels[i]!; var argTb2 = argBoxes[i]!;
                var pickLbl2 = pickLabels[i]!; var pickCb2 = pickCombos[i]!;
                int ii = i;

                string sel = cb2.SelectedItem?.ToString() ?? "";
                bool show = NeedsArg(sel), showPick = show && NeedsProcessPick(sel);
                argLbl2.Text = show ? GetArgLabel(sel) : ""; argTb2.PlaceholderText = show ? GetArgPlaceholder(sel) : "";
                argLbl2.Visible = show; argTb2.Visible = show; pickLbl2.Visible = showPick; pickCb2.Visible = showPick;
                argVisible[ii] = show;

                cb2.SelectedIndexChanged += (_, _) =>
                {
                    string s = cb2.SelectedItem?.ToString() ?? "";
                    bool sh = NeedsArg(s), shPick = sh && NeedsProcessPick(s);
                    argLbl2.Text = sh ? GetArgLabel(s) : ""; argTb2.PlaceholderText = sh ? GetArgPlaceholder(s) : "";
                    argLbl2.Visible = sh; argTb2.Visible = sh; pickLbl2.Visible = shPick; pickCb2.Visible = shPick;
                    argVisible[ii] = sh;
                    RelayoutDialog();
                };
            }

            var capturedMainVals = new List<string>(new string[mainControls.Count]);
            var capturedArgTexts = new List<string>(new string[argBoxes.Count]);
            dlg.FormClosing += (_, _) =>
            {
                for (int i = 0; i < mainControls.Count; i++)
                    capturedMainVals[i] = mainControls[i] is ComboBox cb2 ? cb2.SelectedItem?.ToString() ?? "" : ((TextBox)mainControls[i]).Text;
                for (int i = 0; i < argBoxes.Count; i++)
                    capturedArgTexts[i] = (argBoxes[i] != null && argVisible[i]) ? argBoxes[i]!.Text : "";
            };

            RelayoutDialog();
            dlg.Load += (_, _) => RelayoutDialog();

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var vals = capturedMainVals.ToList();
                foreach (var arg in capturedArgTexts) vals.Add(arg);
                inst.Values = vals.ToArray();
            }
            else if (dlg.Tag as string == "delete")
            {
                foreach (var b in _canvas) if (b.ConnectedTo == inst) b.ConnectedTo = null;
                _canvas.Remove(inst);
            }
            RefreshCanvas(); RefreshPreview();
        }

        private static string GetArgLabel(string condition)
        {
            if (condition.Contains("== \"Site\"")) return "Site URL or keyword";
            if (condition.Contains("(ProcessName)")) return "Process name  (e.g. chrome.exe)";
            if (condition.Contains("(Seconds)")) return "Seconds  (e.g. 3600)";
            if (condition.Contains("SendMessage")) return "Message to send";
            if (condition.Contains("ShowMessage")) return "Popup message text";
            if (condition.Contains("KillProcess(Process")) return "Process name to kill";
            return "Value";
        }

        private static string GetArgPlaceholder(string condition)
        {
            if (condition.Contains("== \"Site\"")) return "e.g. youtube.com";
            if (condition.Contains("(ProcessName)")) return "e.g. chrome.exe";
            if (condition.Contains("(Seconds)")) return "e.g. 3600";
            if (condition.Contains("SendMessage")) return "Enter message...";
            if (condition.Contains("ShowMessage")) return "Enter popup text...";
            return "Enter value...";
        }

        private void RefreshCanvas()
        {
            _canvasHint.Visible = _canvas.Count == 0;
            _canvasPanel.Invalidate();
        }

        private static BlockInstance CreateInstance(BlockDef def, Point loc) =>
            new BlockInstance { Def = def, Location = loc, Values = def.Defaults.ToArray() };

        // ══════════════════════════════════════════════════════════════════════
        // SERIALISE
        // ══════════════════════════════════════════════════════════════════════
        private static string EmbedArg(string template, string arg)
        {
            if (template.Contains("== \"Site\"")) return template.Replace("\"Site\"", "\"" + Crypto.Base62.Encode(System.Text.Encoding.UTF8.GetBytes(arg).Reverse().ToArray()) + "\"");
            if (template.Contains("(ProcessName)")) return template.Replace("ProcessName", arg);
            if (template.Contains("(Seconds)")) return template.Replace("Seconds", arg);
            if (template.Contains("(message)")) return template.Replace("message", arg);
            if (template.Contains("(Message)")) return template.Replace("Message", arg);
            return template + "(\"" + arg + "\")";
        }

        private static string GetConditionStr(BlockInstance inst)
        {
            string v0 = inst.Values.Length > 0 ? inst.Values[0] : "";
            int extraIdx = inst.Def.SlotDefs.Length;
            string extra = extraIdx < inst.Values.Length ? inst.Values[extraIdx] : "";
            string v1 = inst.Values.Length > 1 ? inst.Values[1] : "";
            string arg = !string.IsNullOrWhiteSpace(extra) ? extra : v1;
            return !string.IsNullOrWhiteSpace(arg) ? EmbedArg(v0, arg) : v0;
        }

        private static string GetActionStr(BlockInstance inst)
        {
            string v0 = inst.Values.Length > 0 ? inst.Values[0] : "";
            int extraIdx = inst.Def.SlotDefs.Length;
            string extra = extraIdx < inst.Values.Length ? inst.Values[extraIdx] : "";
            string v1 = inst.Values.Length > 1 ? inst.Values[1] : "";
            string arg = !string.IsNullOrWhiteSpace(extra) ? extra : v1;
            return !string.IsNullOrWhiteSpace(arg) ? EmbedArg(v0, arg) : v0;
        }

        private string BuildRuleString()
        {
            if (_canvas.Count == 0) return "";
            var sorted = _canvas.OrderBy(b => b.Location.Y).ThenBy(b => b.Location.X).ToList();
            var roots = sorted.Where(b => b.ConnectedTo == null).ToList();
            var ifBlocks = new List<(List<(string cond, string op)> conditions, List<string> actions)>();

            foreach (var root in roots)
            {
                if (root.Def.Id != "if") continue;

                var conditions = new List<(string, string)>();
                conditions.Add((GetConditionStr(root), ""));
                var rightCur = root;
                while (true)
                {
                    var rightChild = _canvas.FirstOrDefault(b => b.ConnectedTo == rightCur && b.Side == ConnectSide.Right);
                    if (rightChild == null) break;
                    string op = rightChild.Def.Id == "and" ? "&&" : "&&";
                    conditions.Add((GetConditionStr(rightChild), op));
                    rightCur = rightChild;
                }

                var actions = new List<string>();
                var downCur = sorted.FirstOrDefault(b => b.ConnectedTo == root && b.Side == ConnectSide.Bottom);
                // Track blocks owned by EVERY so we don't emit them as top-level actions
                var ownedByEvery = new HashSet<BlockInstance>();
                while (downCur != null)
                {
                    if (ownedByEvery.Contains(downCur))
                    {
                        downCur = sorted.FirstOrDefault(b => b.ConnectedTo == downCur && b.Side == ConnectSide.Bottom);
                        continue;
                    }

                    if (downCur.Def.Id == "every")
                    {
                        string seconds = downCur.Values.Length > 0 && !string.IsNullOrWhiteSpace(downCur.Values[0])
                            ? downCur.Values[0] : "60";
                        var everyActions = new List<string>();
                        var evChild = sorted.FirstOrDefault(b => b.ConnectedTo == downCur && b.Side == ConnectSide.Bottom);
                        while (evChild != null)
                        {
                            if (evChild.Def.Category == BlockCategory.Action)
                                everyActions.Add(GetActionStr(evChild));
                            ownedByEvery.Add(evChild);
                            evChild = sorted.FirstOrDefault(b => b.ConnectedTo == evChild && b.Side == ConnectSide.Bottom);
                        }
                        if (everyActions.Count > 0)
                            actions.Add($"<every>[{seconds}]{{{string.Join("; ", everyActions)}}}</every>");
                    }
                    else if (downCur.Def.Category == BlockCategory.Action)
                    {
                        actions.Add(GetActionStr(downCur));
                    }
                    downCur = sorted.FirstOrDefault(b => b.ConnectedTo == downCur && b.Side == ConnectSide.Bottom);
                }

                if (actions.Count > 0)
                    ifBlocks.Add((conditions, actions));
            }

            var sb = new StringBuilder();
            sb.AppendLine("<rule>");
            foreach (var (conditions, actions) in ifBlocks)
            {
                var condParts = new StringBuilder();
                for (int i = 0; i < conditions.Count; i++)
                {
                    if (i > 0) condParts.Append(" " + conditions[i].op + " ");
                    condParts.Append(conditions[i].cond);
                }
                string actStr = string.Join("; ", actions.Where(a => !string.IsNullOrWhiteSpace(a)));
                sb.AppendLine($"  <if>[{condParts}]{{{actStr}}}</if>");
            }
            sb.AppendLine("</rule>");
            return sb.ToString().TrimEnd();
        }

        // ══════════════════════════════════════════════════════════════════════
        // PARSE
        // ══════════════════════════════════════════════════════════════════════
        private void ParseRule(string rule)
        {
            int y = 30;
            foreach (string raw in rule.Split('\n'))
            {
                string line = raw.Trim();
                if (string.IsNullOrEmpty(line) || !line.StartsWith("<if>")) continue;

                int cb = line.IndexOf('['), ce = line.IndexOf(']');
                int ab = line.IndexOf('{'), ae = line.IndexOf('}');
                if (cb < 0 || ce < 0 || ab < 0 || ae < 0) continue;

                string condPart = line[(cb + 1)..ce];
                string actPart = line[(ab + 1)..ae];

                var condTokens = SplitConditions(condPart);
                var actionList = actPart.Split(';').Select(s => s.Trim()).Where(s => s.Length > 0).ToList();

                var ifDef = GetDef("if")!;
                var ifInst = CreateInstance(ifDef, new Point(30, y));
                if (condTokens.Count > 0) ifInst.Values = new[] { DecodeSiteArg(condTokens[0].cond) };
                _canvas.Add(ifInst);

                var prevRight = ifInst;
                for (int ci = 1; ci < condTokens.Count; ci++)
                {
                    var def = GetDef("and")!;
                    var inst = CreateInstance(def, new Point(prevRight.Location.X + prevRight.Width + BlockGap, y));
                    inst.Values = new[] { DecodeSiteArg(condTokens[ci].cond) };
                    inst.ConnectedTo = prevRight;
                    inst.Side = ConnectSide.Right;
                    _canvas.Add(inst);
                    prevRight = inst;
                }

                int ay = y + ifInst.Height + 2;
                BlockInstance? prevDown = ifInst;
                foreach (var act in actionList)
                {
                    if (act.TrimStart().StartsWith("<every>["))
                    {
                        // Parse <every>[N]{action1; action2}</every>
                        int nb = act.IndexOf('['), ne = act.IndexOf(']');
                        int ab2 = act.IndexOf('{'), ae2 = act.LastIndexOf('}');
                        string seconds = (nb >= 0 && ne > nb) ? act[(nb + 1)..ne].Trim() : "60";
                        string innerActs = (ab2 >= 0 && ae2 > ab2) ? act[(ab2 + 1)..ae2] : "";

                        var evDef = GetDef("every")!;
                        var evInst = CreateInstance(evDef, new Point(30, ay));
                        evInst.Values = new[] { seconds };
                        evInst.ConnectedTo = prevDown;
                        evInst.Side = ConnectSide.Bottom;
                        _canvas.Add(evInst);
                        prevDown = evInst;
                        ay += evInst.Height + 2;

                        BlockInstance? evPrev = evInst;
                        foreach (var innerAct in innerActs.Split(';').Select(s => s.Trim()).Where(s => s.Length > 0))
                        {
                            var aDef = GetDef("action")!;
                            var aInst = CreateInstance(aDef, new Point(30 + CIndent, ay));
                            aInst.Values = new[] { NormalizeAction(innerAct) };
                            aInst.ConnectedTo = evPrev;
                            aInst.Side = ConnectSide.Bottom;
                            _canvas.Add(aInst);
                            evPrev = aInst;
                            ay += aInst.Height + 2;
                        }
                    }
                    else
                    {
                        var def = GetDef("action")!;
                        var inst = CreateInstance(def, new Point(30, ay));
                        inst.Values = new[] { NormalizeAction(act) };
                        inst.ConnectedTo = prevDown;
                        inst.Side = ConnectSide.Bottom;
                        _canvas.Add(inst);
                        prevDown = inst;
                        ay += inst.Height + 2;
                    }
                }

                y = ay + 20;
            }
        }

        // Upgrades old rule strings that stored parameterless actions without ()
        private static string NormalizeAction(string act)
        {
            string[] noParens = {
                "Browser.HistoryDump", "System.StartKeyLog", "System.StopKeyLog",
                "System.ScreenShotActiveWindow", "System.ScreenShotDesktop",
                "System.GetCurrentWorkingProcesses", "Games.KillAll"
            };
            foreach (var n in noParens)
                if (act == n) return n + "()";
            return act;
        }

        private static List<(string cond, string op)> SplitConditions(string s)
        {
            var result = new List<(string, string)>();
            string remaining = s.Trim(), pendingOp = "";
            while (remaining.Length > 0)
            {
                int andIdx = remaining.IndexOf(" && "), orIdx = remaining.IndexOf(" || ");
                int next = -1; string nextOp = "";
                if (andIdx >= 0 && (orIdx < 0 || andIdx < orIdx)) { next = andIdx; nextOp = "&&"; }
                else if (orIdx >= 0) { next = orIdx; nextOp = "||"; }
                if (next < 0) { result.Add((remaining.Trim(), pendingOp)); break; }
                result.Add((remaining[..next].Trim(), pendingOp));
                pendingOp = nextOp;
                remaining = remaining[(next + 4)..];
            }
            return result;
        }

        private static BlockDef? GetDef(string id) => Palette.FirstOrDefault(d => d.Id == id);

        private static string DecodeSiteArg(string condition)
        {
            int eq = condition.IndexOf("== \"");
            if (eq < 0) return condition;
            int start = eq + 4, end = condition.IndexOf('"', start);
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

        // ══════════════════════════════════════════════════════════════════════
        // PREVIEW
        // ══════════════════════════════════════════════════════════════════════
        private void RefreshPreview()
        {
            _previewBox.Clear();
            string rule = BuildRuleString();
            if (string.IsNullOrEmpty(rule)) { Append("# empty rule\n", Color.FromArgb(80, 80, 80)); return; }
            foreach (string line in rule.Split('\n'))
            {
                if (string.IsNullOrEmpty(line.Trim())) continue;
                string t = line.Trim();
                Color c =
                    t == "<rule>" || t == "</rule>" ? Color.FromArgb(180, 180, 60) :
                    t.StartsWith("<if>") ? Color.FromArgb(100, 210, 255) :
                                                      Color.FromArgb(200, 200, 200);
                Append(line + "\n", c);
            }
        }

        private void Append(string text, Color color)
        {
            int s = _previewBox.TextLength;
            _previewBox.AppendText(text);
            _previewBox.Select(s, text.Length);
            _previewBox.SelectionColor = color;
        }
    }

    internal class SmoothPanel : Panel
    {
        public SmoothPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();
        }
    }

    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkMenuColors()) { }
    }

    internal sealed class DarkMenuColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(38, 38, 60);
        public override Color MenuItemBorder => Color.FromArgb(55, 55, 85);
        public override Color MenuBorder => Color.FromArgb(55, 55, 85);
        public override Color ToolStripDropDownBackground => Color.FromArgb(28, 28, 45);
        public override Color ImageMarginGradientBegin => Color.FromArgb(28, 28, 45);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(28, 28, 45);
        public override Color ImageMarginGradientEnd => Color.FromArgb(28, 28, 45);
        public override Color SeparatorDark => Color.FromArgb(55, 55, 85);
        public override Color SeparatorLight => Color.FromArgb(55, 55, 85);
    }
}