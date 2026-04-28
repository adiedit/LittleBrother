using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Installer
{
    public partial class Form1 : Form
    {
        // ── Status bar ────────────────────────────────────────────────────────
        private Panel _statusBar = null!;
        private Label _statusLabel = null!;
        private System.Windows.Forms.Timer _dotTimer = null!;
        private int _dotCount = 0;
        private string _statusBase = "";   // text without the animated dots
        private bool _animating = false;

        // Call once after InitializeComponent()
        private void InitStatusBar()
        {
            // ── Bar panel (docked to bottom of form) ──────────────────────────
            _statusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.FromArgb(22, 22, 36),
            };

            // Left accent strip
            var accent = new Panel
            {
                Width = 3,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(99, 102, 241),
            };

            // Status label
            _statusLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = Color.Transparent,
                Padding = new Padding(8, 0, 0, 0),
                Text = "Ready",
            };

            // Animated dot indicator (custom-painted)
            var dots = new DotsIndicator
            {
                Width = 40,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(22, 22, 36),
            };

            _statusBar.Controls.Add(_statusLabel);
            _statusBar.Controls.Add(accent);
            _statusBar.Controls.Add(dots);
            Controls.Add(_statusBar);
            _statusBar.BringToFront();

            // ── Timer drives the dot animation ────────────────────────────────
            _dotTimer = new System.Windows.Forms.Timer { Interval = 420 };
            _dotTimer.Tick += (s, e) =>
            {
                if (!_animating) return;
                _dotCount = (_dotCount + 1) % 4;
                string trail = new string('.', _dotCount);
                _statusLabel.Text = _statusBase + trail;
                _statusLabel.ForeColor = Color.FromArgb(148, 163, 184);
                dots.Step = _dotCount;
                dots.Invalidate();
            };
            _dotTimer.Start();
        }

        // ── Public helpers ────────────────────────────────────────────────────

        /// Show an animated "connecting…" style message
        private void SetStatus(string message, StatusKind kind = StatusKind.Info)
        {
            _statusBase = message;
            _animating = (kind == StatusKind.Connecting);
            _dotCount = 0;

            Color fg = kind switch
            {
                StatusKind.Connecting => Color.FromArgb(99, 102, 241),
                StatusKind.Success => Color.FromArgb(34, 197, 94),
                StatusKind.Error => Color.FromArgb(239, 68, 68),
                _ => Color.FromArgb(148, 163, 184),
            };

            // Find the accent strip and recolor it
            foreach (Control c in _statusBar.Controls)
                if (c is Panel p && c != _statusLabel)
                    p.BackColor = fg;

            _statusLabel.ForeColor = fg;
            _statusLabel.Text = message + (_animating ? "" : "");
        }

        public enum StatusKind { Info, Connecting, Success, Error }

        // ── Dots indicator (three circles that light up one by one) ───────────
        private sealed class DotsIndicator : Control
        {
            [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
            public int Step { get; set; } = 0;

            public DotsIndicator()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.OptimizedDoubleBuffer, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(BackColor);

                const int r = 4;
                const int gap = 9;
                int totalW = 3 * r * 2 + 2 * gap;
                int startX = (Width - totalW) / 2 + r;
                int cy = Height / 2;

                for (int i = 0; i < 3; i++)
                {
                    int cx = startX + i * (r * 2 + gap);
                    bool lit = (Step > 0) && (i < Step);
                    var color = lit
                        ? Color.FromArgb(99, 102, 241)
                        : Color.FromArgb(55, 55, 85);
                    using var brush = new SolidBrush(color);
                    g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
                }
            }
        }
    }
}