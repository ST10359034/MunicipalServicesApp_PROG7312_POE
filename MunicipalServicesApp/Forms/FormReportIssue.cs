using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MunicipalServicesApp.Data;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Forms
{
    public partial class FormReportIssue : Form
    {
        // Full-screen state
        private bool _isFullScreen;
        private FormWindowState _prevState;
        private FormBorderStyle _prevBorder;
        private Rectangle _prevBounds;

        // Engagement tips
        private readonly string[] _tips = new string[]
        {
            "Thanks for improving your community!",
            "Attach a photo if possible.",
            "Be specific with the location (street/landmark).",
            "Clear descriptions speed up response."
        };
        private int _tipIndex;

        public FormReportIssue()
        {
            InitializeComponent();

            // Menu
            this.exitToolStripMenuItem.Click += (s, e) => this.Close();
            this.aboutToolStripMenuItem.Click += (s, e) =>
                MessageBox.Show(this,
                    "Report an issue with location, category, description, and optional media.",
                    "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.fullScreenToolStripMenuItem.Click += (s, e) =>
                ToggleFullScreen(this.fullScreenToolStripMenuItem.Checked);

            // Header/back and bottom back
            this.btnHeaderBack.Click += (s, e) => this.Close();
            this.btnBack.Click += (s, e) => this.Close();

            // Buttons
            this.btnAttach.Click += BtnAttach_Click;
            this.btnSubmit.Click += BtnSubmit_Click;

            // Encouragement ticker
            this.timerEncourage.Interval = 4000;
            this.timerEncourage.Tick += TimerEncourage_Tick;
            this.timerEncourage.Start();

            // Categories
            this.cmbCategory.Items.Clear();
            this.cmbCategory.Items.AddRange(new object[]
            {
                "Sanitation",
                "Roads",
                "Water & Utilities",
                "Street Lighting",
                "Illegal Dumping",
                "Other"
            });

            // Keyboard shortcuts
            this.KeyPreview = true;
            this.KeyDown += FormReportIssue_KeyDown;

            // Initial UI state
            this.statusLabel.Text = "Ready";
            this.lblStatus.Text = "Status: —";
            this.progressBar.Value = 0;
            this.lblEncourage.Text = _tips[0];

            // Responsive behavior
            SetupResponsive();
        }

        // ====== Event handlers ======

        private void FormReportIssue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                this.fullScreenToolStripMenuItem.Checked = !this.fullScreenToolStripMenuItem.Checked;
                ToggleFullScreen(this.fullScreenToolStripMenuItem.Checked);
                e.Handled = true;
            }
        }

        private void TimerEncourage_Tick(object sender, EventArgs e)
        {
            _tipIndex = (_tipIndex + 1) % _tips.Length;
            this.lblEncourage.Text = _tips[_tipIndex];
        }

        private void BtnAttach_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select media to attach";
                ofd.Multiselect = true;
                ofd.Filter =
                    "Images (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif|" +
                    "Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|" +
                    "All files (*.*)|*.*";
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    foreach (var path in ofd.FileNames)
                    {
                        if (!lstMedia.Items.Contains(path))
                            lstMedia.Items.Add(path);
                    }
                    statusLabel.Text = ofd.FileNames.Length + " file(s) attached";
                }
            }
        }

        private async void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            // Create and store
            var issue = new Issue();
            issue.Id = Guid.NewGuid();
            issue.Location = txtLocation.Text.Trim();
            issue.Category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : "";
            issue.Description = rtbDescription.Text.Trim();
            issue.CreatedAt = DateTime.Now;

            for (int i = 0; i < lstMedia.Items.Count; i++)
                issue.Attachments.Add(lstMedia.Items[i].ToString());

            issue.StatusHistory.Add(IssueStage.Submitted);
            IssueStore.Add(issue);

            // Engagement/progress simulation
            progressBar.Value = 0;
            lblStatus.Text = "Status: Submitted";
            statusLabel.Text = "Ticket " + issue.Id.ToString() + " submitted";
            await Task.Delay(600);

            progressBar.Value = 33;
            issue.StatusHistory.Add(IssueStage.Triaged);
            lblStatus.Text = "Status: Triaged";
            await Task.Delay(800);

            progressBar.Value = 66;
            await Task.Delay(800);

            progressBar.Value = 100;
            issue.StatusHistory.Add(IssueStage.Assigned);
            lblStatus.Text = "Status: Assigned";

            MessageBox.Show(this,
                "Your issue has been submitted.\n\nTicket ID:\n" + issue.Id.ToString(),
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }

        // ====== Validation & helpers ======

        private bool ValidateFields()
        {
            bool ok = true;
            errorProvider1.SetError(txtLocation, "");
            errorProvider1.SetError(cmbCategory, "");
            errorProvider1.SetError(rtbDescription, "");

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                errorProvider1.SetError(txtLocation, "Location is required.");
                ok = false;
            }
            if (cmbCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cmbCategory, "Please select a category.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                errorProvider1.SetError(rtbDescription, "Please describe the issue.");
                ok = false;
            }

            if (!ok)
            {
                MessageBox.Show(this, "Please complete all required fields.",
                                "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                statusLabel.Text = "Validation failed";
            }
            return ok;
        }

        private void ClearForm()
        {
            txtLocation.Text = "";
            cmbCategory.SelectedIndex = -1;
            rtbDescription.Text = "";
            lstMedia.Items.Clear();
            progressBar.Value = 0;
            lblStatus.Text = "Status: —";
            statusLabel.Text = "Ready";
        }

        // ====== Full-screen toggle ======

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

        // ====== Responsive centering & scaling ======

        private void SetupResponsive()
        {
            // Make input column fill available width
            if (this.tlpForm.ColumnStyles.Count >= 2)
            {
                this.tlpForm.ColumnStyles[1].SizeType = SizeType.Percent;
                this.tlpForm.ColumnStyles[1].Width = 100F;
            }

            // In attachments grid, second column fills
            if (this.tlpAttach.ColumnStyles.Count >= 2)
            {
                this.tlpAttach.ColumnStyles[1].SizeType = SizeType.Percent;
                this.tlpAttach.ColumnStyles[1].Width = 100F;
            }

            // Controls dock to fill horizontally; description also grows vertically
            this.txtLocation.Dock = DockStyle.Fill;
            this.cmbCategory.Dock = DockStyle.Fill;
            this.rtbDescription.Dock = DockStyle.Fill;
            this.lstMedia.Dock = DockStyle.Fill;
            this.progressBar.Dock = DockStyle.Fill;

            // Let the description row take remaining height
            if (this.tlpForm.RowStyles.Count >= 4)
            {
                this.tlpForm.RowStyles[3].SizeType = SizeType.Percent; // rich text row
                this.tlpForm.RowStyles[3].Height = 100F;
            }

            // Fill the centered column
            this.tlpForm.Dock = DockStyle.Fill;
            this.cardForm.Dock = DockStyle.Fill;

            // Recompute center width on resize
            this.tlpOuter.Padding = new Padding(0, 12, 0, 12);
            this.Resize += FormReportIssue_Resize;
            ApplyCenterWidth();
        }

        private void FormReportIssue_Resize(object sender, EventArgs e)
        {
            ApplyCenterWidth();
        }

        private void ApplyCenterWidth()
        {
            // Center column ~60% of window width (clamped)
            int w = this.ClientSize.Width;
            int centerWidth = (int)(w * 0.60);
            if (centerWidth < 640) centerWidth = 640;
            if (centerWidth > 1100) centerWidth = 1100;

            var cols = this.tlpOuter.ColumnStyles;
            if (cols.Count >= 3)
            {
                cols[1].SizeType = SizeType.Absolute;
                cols[1].Width = centerWidth;
            }
        }
    }
}
