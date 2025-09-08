using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp.Forms
{
    public partial class FormMain : Form
    {
        private bool _isFullScreen;
        private FormWindowState _prevState;
        private FormBorderStyle _prevBorder;
        private Rectangle _prevBounds;

        public FormMain()
        {
            InitializeComponent();

            // Keyboard shortcut for F11
            this.KeyPreview = true;
            this.KeyDown += FormMain_KeyDown;

            // Menu events
            this.exitToolStripMenuItem.Click += (s, e) => this.Close();
            this.aboutToolStripMenuItem.Click += (s, e) =>
                MessageBox.Show(this, "Municipal Services — Part 1\nWindows Forms (.NET Framework 4.8)",
                                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.fullScreenToolStripMenuItem.Click += (s, e) =>
                ToggleFullScreen(this.fullScreenToolStripMenuItem.Checked);

            // Buttons
            this.btnReport.Click += BtnReport_Click;

            // Responsive menu buttons
            this.Resize += FormMain_Resize;
            ApplyMenuResponsive();

            this.statusLabel.Text = "Ready";
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
            using (var f = new FormReportIssue())
            {
                f.ShowDialog(this);
            }
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                this.fullScreenToolStripMenuItem.Checked = !this.fullScreenToolStripMenuItem.Checked;
                ToggleFullScreen(this.fullScreenToolStripMenuItem.Checked);
                e.Handled = true;
            }
        }

        private void ToggleFullScreen(bool on)
        {
            if (on && !_isFullScreen)
            {
                _prevBorder = this.FormBorderStyle;
                _prevState = this.WindowState;
                _prevBounds = this.Bounds;

                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                _isFullScreen = true;
            }
            else if (!on && _isFullScreen)
            {
                this.FormBorderStyle = _prevBorder;
                this.WindowState = _prevState;
                this.Bounds = _prevBounds;
                _isFullScreen = false;
            }
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            ApplyMenuResponsive();
        }

        // >>> Prevent last button from being covered; scale heights with window
        private void ApplyMenuResponsive()
        {
            // Base button height scales with window height (clamped)
            int h = this.ClientSize.Height;
            int bh = Math.Max(52, Math.Min(84, (int)(h * 0.08)));   // 8% of window height
            int row = bh + 10;                                      // add breathing room so corners aren't clipped

            if (this.tlpButtons.RowStyles.Count >= 3)
            {
                this.tlpButtons.RowStyles[0].Height = row;
                this.tlpButtons.RowStyles[1].Height = row;
                this.tlpButtons.RowStyles[2].Height = row;
            }

            // Extra bottom padding so the last row never sits flush with the status strip
            this.tlpButtons.Padding = new Padding(24, 12, 24, Math.Max(24, bh / 2));
        }
    }
}


