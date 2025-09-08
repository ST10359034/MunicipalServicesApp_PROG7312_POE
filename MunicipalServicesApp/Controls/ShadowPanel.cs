using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MunicipalServicesApp.Controls
{
    // Simple "card" with soft shadow + rounded corners for a modern look.
    public class ShadowPanel : Panel
    {
        public int CornerRadius { get; set; } = 8;
        public int ShadowOffset { get; set; } = 6; // px down/right
        public Color ShadowColor { get; set; } = Color.FromArgb(40, 0, 0, 0);
        public Color BorderColor { get; set; } = Color.FromArgb(220, 225, 230);
        public int BorderThickness { get; set; } = 1;
        public Color FillColor { get; set; } = Color.White;

        public ShadowPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.UserPaint, true);
            this.BackColor = Color.Transparent;
            this.Padding = new Padding(16);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectMain = new Rectangle(0, 0, this.Width - ShadowOffset - 1, this.Height - ShadowOffset - 1);
            Rectangle rectShadow = new Rectangle(ShadowOffset, ShadowOffset, this.Width - ShadowOffset - 1, this.Height - ShadowOffset - 1);

            using (GraphicsPath pathShadow = GetRoundedPath(rectShadow, CornerRadius))
            using (SolidBrush sbShadow = new SolidBrush(ShadowColor))
            {
                g.FillPath(sbShadow, pathShadow);
            }

            using (GraphicsPath pathMain = GetRoundedPath(rectMain, CornerRadius))
            using (SolidBrush sbFill = new SolidBrush(FillColor))
            using (Pen penBorder = new Pen(BorderColor, BorderThickness))
            {
                g.FillPath(sbFill, pathMain);
                g.DrawPath(penBorder, pathMain);
            }
        }

        private static GraphicsPath GetRoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(r);
                path.CloseFigure();
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
