using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CrosshairOverlay
{
    public class OverlayForm : Form
    {
        private CrosshairConfig config;
        private bool isVisible = true;

        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_TRANSPARENT = 0x20;

        public OverlayForm(CrosshairConfig cfg)
        {
            config = cfg;
            InitializeOverlay();
        }

        private void InitializeOverlay()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;
            this.DoubleBuffered = true;

            int size = 200;
            Screen screen = Screen.PrimaryScreen;
            this.Size = new Size(size, size);
            this.Location = new Point(
                (screen.Bounds.Width - size) / 2,
                (screen.Bounds.Height - size) / 2
            );

            int initialStyle = GetWindowLong(this.Handle, GWL_EXSTYLE);
            SetWindowLong(this.Handle, GWL_EXSTYLE, initialStyle | WS_EX_LAYERED | WS_EX_TRANSPARENT);
        }

        public void UpdateConfig(CrosshairConfig cfg)
        {
            config = cfg;
            this.Invalidate();
        }

        public void ToggleVisibility()
        {
            isVisible = !isVisible;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!isVisible) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int centerX = this.Width / 2;
            int centerY = this.Height / 2;

            Color mainColor = config.GetColor();
            Color outlineColor = Color.Black;

            using (Pen outlinePen = new Pen(outlineColor, config.Thickness + (config.OutlineEnabled ? config.OutlineThickness * 2 : 0)))
            using (Pen mainPen = new Pen(mainColor, config.Thickness))
            {
                int halfTopBar = config.TopBarWidth / 2;
                int gapOffset = config.CenterGap / 2;

                if (config.OutlineEnabled)
                {
                    g.DrawLine(outlinePen, centerX - halfTopBar, centerY, centerX + halfTopBar, centerY);
                    g.DrawLine(outlinePen, centerX, centerY + gapOffset, centerX, centerY + gapOffset + config.VerticalLineHeight);
                }

                g.DrawLine(mainPen, centerX - halfTopBar, centerY, centerX + halfTopBar, centerY);
                g.DrawLine(mainPen, centerX, centerY + gapOffset, centerX, centerY + gapOffset + config.VerticalLineHeight);
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT;
                return cp;
            }
        }
    }
}