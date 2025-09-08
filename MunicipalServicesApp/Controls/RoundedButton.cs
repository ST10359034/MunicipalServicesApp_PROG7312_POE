using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MunicipalServicesApp.Controls
{
    // Rounded, modern WinForms button (C# 7.3 / .NET Framework friendly)
    public class RoundedButton : Button
    {
        public int CornerRadius { get; set; } = 12;
        public int BorderThickness { get; set; } = 0;
        public Color BorderColor { get; set; } = Color.Transparent;

        public Color FillColor { get; set; } = Color.FromArgb(37, 99, 235);      // primary
        public Color HoverColor { get; set; } = Color.FromArgb(59, 130, 246);    // hover
        public Color PressedColor { get; set; } = Color.FromArgb(29, 78, 216);   // pressed

        public Color FillColorDisabled { get; set; } = Color.FromArgb(226, 232, 240);
        public Color ForeColorDisabled { get; set; } = Color.FromArgb(71, 85, 105);

        private bool _hover;
        private bool _pressed;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            Padding = new Padding(6, 4, 6, 4);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); UpdateRegion(); }

        private void UpdateRegion()
        {
            using (var path = GetRoundRect(ClientRectangle, CornerRadius))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            rect.Inflate(-1, -1);

            Color fill;
            Color textCol = Enabled ? ForeColor : ForeColorDisabled;

            if (!Enabled) fill = FillColorDisabled;
            else if (_pressed) fill = PressedColor;
            else if (_hover) fill = HoverColor;
            else fill = FillColor;

            using (var path = GetRoundRect(rect, CornerRadius))
            using (var b = new SolidBrush(fill))
            {
                e.Graphics.FillPath(b, path);
                if (BorderThickness > 0 && BorderColor.A > 0)
                {
                    using (var pen = new Pen(BorderColor, BorderThickness))
                        e.Graphics.DrawPath(pen, path);
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                textCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath GetRoundRect(Rectangle r, int radius)
        {
            var d = radius * 2;
            var path = new GraphicsPath();
            if (radius <= 0) { path.AddRectangle(r); path.CloseFigure(); return path; }

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}


