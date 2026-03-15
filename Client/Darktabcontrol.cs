using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Client
{
    // ── Borderless dark TabPage ───────────────────────────────────────────────
    public class DarkTabPage : TabPage
    {
        private static readonly Color BgColor = Color.FromArgb(28, 28, 45);

        public DarkTabPage() { BackColor = BgColor; }
        public DarkTabPage(string text) : base(text) { BackColor = BgColor; }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCPAINT = 0x0085;
            const int WM_ERASEBKGND = 0x0014;

            if (m.Msg == WM_NCPAINT)
            {
                m.Result = IntPtr.Zero;
                return;
            }
            if (m.Msg == WM_ERASEBKGND)
            {
                using Graphics g = Graphics.FromHdc(m.WParam);
                g.Clear(BgColor);
                m.Result = (IntPtr)1;
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
            => e.Graphics.Clear(BgColor);
    }

    // ── Dark RichTextBox ──────────────────────────────────────────────────────
    public class DarkRichTextBox : RichTextBox
    {
        private static readonly Color BgColor = Color.FromArgb(38, 38, 60);
        private static readonly Color FgColor = Color.FromArgb(226, 232, 240);
        private static readonly Color BorderNormal = Color.FromArgb(55, 55, 85);
        private static readonly Color BorderFocus = Color.FromArgb(99, 102, 241);
        private static readonly Color PlaceholderFg = Color.FromArgb(100, 116, 139);

        private string _placeholder = "";
        private bool _focused = false;

        public string PlaceholderText
        {
            get => _placeholder;
            set { _placeholder = value; Invalidate(); }
        }

        public DarkRichTextBox()
        {
            BackColor = BgColor;
            ForeColor = FgColor;
            BorderStyle = BorderStyle.None;
            ScrollBars = RichTextBoxScrollBars.Vertical;
            Font = new Font("Segoe UI", 9.5F);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            _focused = true;
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            _focused = false;
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            const int WM_PAINT = 0x000F;
            if (m.Msg == WM_PAINT)
            {
                using Graphics g = Graphics.FromHwnd(Handle);

                Color borderColor = _focused ? BorderFocus : BorderNormal;
                using var pen = new Pen(borderColor, 1);
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

                if (TextLength == 0 && !string.IsNullOrEmpty(_placeholder))
                {
                    using var brush = new SolidBrush(PlaceholderFg);
                    using var font = new Font("Segoe UI", 9.5F);
                    g.DrawString(_placeholder, font, brush, new PointF(3, 3));
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
            => e.Graphics.Clear(BgColor);
    }

    // ── Dark TabControl ───────────────────────────────────────────────────────
    public class DarkTabControl : TabControl
    {
        private const int TCM_ADJUSTRECT = 0x1328;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        private static readonly Color BgColor = Color.FromArgb(28, 28, 45);
        private static readonly Color StripBg = Color.FromArgb(22, 22, 36);
        private static readonly Color AccentColor = Color.FromArgb(99, 102, 241);
        private static readonly Color TextActive = Color.FromArgb(226, 232, 240);
        private static readonly Color TextInactive = Color.FromArgb(100, 116, 139);
        private static readonly Color SepColor = Color.FromArgb(38, 38, 60);

        public DarkTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
            Appearance = TabAppearance.FlatButtons;
            ItemSize = new Size(0, 28);
            Padding = new Point(12, 0);
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            bool selected = e.Index == SelectedIndex;
            Rectangle r = GetTabRect(e.Index);
            r.Inflate(1, 1);

            g.FillRectangle(new SolidBrush(selected ? BgColor : StripBg), r);

            if (selected)
                g.FillRectangle(new SolidBrush(AccentColor),
                    new Rectangle(r.Left, r.Bottom - 2, r.Width, 2));

            string text = TabPages[e.Index].Text;
            var font = new Font("Segoe UI", 8.5F,
                selected ? FontStyle.Bold : FontStyle.Regular);
            Color color = selected ? TextActive : TextInactive;
            var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(text, font, new SolidBrush(color), r, sf);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_ERASEBKGND = 0x0014;
            const int WM_PAINT = 0x000F;
            const int WM_NCPAINT = 0x0085;

            if (m.Msg == TCM_ADJUSTRECT && !DesignMode)
            {
                var rc = (RECT)m.GetLParam(typeof(RECT));
                rc.Left -= 4;
                rc.Top -= 2;
                rc.Right += 4;
                rc.Bottom += 4;
                Marshal.StructureToPtr(rc, m.LParam, true);
                base.WndProc(ref m);
                return;
            }
            if (m.Msg == WM_NCPAINT)
            {
                m.Result = IntPtr.Zero;
                return;
            }
            if (m.Msg == WM_ERASEBKGND)
            {
                using Graphics g = Graphics.FromHdc(m.WParam);
                // Only fill the strip area at the top — do NOT clear the
                // full control or it wipes out the tab page children
                int h = ItemSize.Height + 2;
                g.FillRectangle(new SolidBrush(StripBg), 0, 0, Width, h);
                m.Result = (IntPtr)1;
                return;
            }
            if (m.Msg == WM_PAINT)
            {
                base.WndProc(ref m);
                using Graphics g = CreateGraphics();
                // Only repaint the strip and headers — not the full control
                PaintStrip(g);
                PaintAllHeaders(g);
                return;
            }
            base.WndProc(ref m);
        }

        private void PaintStrip(Graphics g)
        {
            int h = ItemSize.Height + 2;
            g.FillRectangle(new SolidBrush(StripBg), 0, 0, Width, h);
            g.FillRectangle(new SolidBrush(SepColor), 0, h, Width, 1);
        }

        private void PaintAllHeaders(Graphics g)
        {
            for (int i = 0; i < TabCount; i++)
                OnDrawItem(new DrawItemEventArgs(
                    g, Font, GetTabRect(i), i,
                    i == SelectedIndex
                        ? DrawItemState.Selected
                        : DrawItemState.Default));
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is TabPage tp)
            {
                tp.BackColor = BgColor;
                tp.BorderStyle = BorderStyle.None;
            }
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
            Update();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}