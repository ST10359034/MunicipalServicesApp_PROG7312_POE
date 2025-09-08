namespace MunicipalServicesApp.Forms
{
    partial class FormReportIssue
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        internal System.Windows.Forms.ToolStripMenuItem fullScreenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private System.Windows.Forms.StatusStrip statusMain;
        internal System.Windows.Forms.ToolStripStatusLabel statusLabel;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnHeaderBack;

        private System.Windows.Forms.TableLayoutPanel tlpOuter; // centers content
        private MunicipalServicesApp.Controls.ShadowPanel cardForm;

        internal System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblLocation;
        internal System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblCategory;
        internal System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDescription;
        internal System.Windows.Forms.RichTextBox rtbDescription;

        internal System.Windows.Forms.TableLayoutPanel tlpAttach;
        internal System.Windows.Forms.Button btnAttach;
        internal System.Windows.Forms.ListBox lstMedia;

        internal System.Windows.Forms.Label lblEncourage;
        internal System.Windows.Forms.Label lblStatus;
        internal System.Windows.Forms.ProgressBar progressBar;

        private System.Windows.Forms.FlowLayoutPanel flpActions;
        internal System.Windows.Forms.Button btnSubmit;
        internal System.Windows.Forms.Button btnBack;

        internal System.Windows.Forms.Timer timerEncourage;
        internal System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnHeaderBack = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();

            this.tlpOuter = new System.Windows.Forms.TableLayoutPanel();
            this.cardForm = new MunicipalServicesApp.Controls.ShadowPanel();

            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();

            this.tlpAttach = new System.Windows.Forms.TableLayoutPanel();
            this.btnAttach = new System.Windows.Forms.Button();
            this.lstMedia = new System.Windows.Forms.ListBox();

            this.lblEncourage = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();

            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.timerEncourage = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);

            this.menuMain.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.tlpOuter.SuspendLayout();
            this.cardForm.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.tlpAttach.SuspendLayout();
            this.flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // menuMain
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.fileToolStripMenuItem, this.viewToolStripMenuItem, this.helpToolStripMenuItem});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Size = new System.Drawing.Size(900, 24);
            this.menuMain.TabIndex = 0;

            // File
            this.fileToolStripMenuItem.Text = "&File";
            this.exitToolStripMenuItem.Text = "E&xit";
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.exitToolStripMenuItem });

            // View
            this.viewToolStripMenuItem.Text = "&View";
            this.fullScreenToolStripMenuItem.Text = "&Full Screen\tF11";
            this.fullScreenToolStripMenuItem.CheckOnClick = true;
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.fullScreenToolStripMenuItem });

            // Help
            this.helpToolStripMenuItem.Text = "&Help";
            this.aboutToolStripMenuItem.Text = "&About";
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.aboutToolStripMenuItem });

            // statusMain
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.statusLabel });
            this.statusMain.Location = new System.Drawing.Point(0, 576);
            this.statusMain.Name = "statusMain";
            this.statusMain.Size = new System.Drawing.Size(900, 22);
            this.statusMain.TabIndex = 6;

            // statusLabel
            this.statusLabel.Text = "Ready";

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeader);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 24);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(900, 64);
            this.headerPanel.TabIndex = 1;

            // btnHeaderBack
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(12, 16);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(68, 32);
            this.btnHeaderBack.TabIndex = 0;
            this.btnHeaderBack.Text = "← Back";
            this.btnHeaderBack.UseVisualStyleBackColor = true;

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(90, 17);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(148, 30);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Report Issues";

            // tlpOuter (center: 50% | 640px | 50%)
            this.tlpOuter.ColumnCount = 3;
            this.tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 640F));
            this.tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpOuter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOuter.Location = new System.Drawing.Point(0, 88);
            this.tlpOuter.Name = "tlpOuter";
            this.tlpOuter.RowCount = 1;
            this.tlpOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOuter.TabIndex = 2;

            // cardForm
            this.cardForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardForm.Margin = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.cardForm.Name = "cardForm";
            this.cardForm.Size = new System.Drawing.Size(640, 380);
            this.tlpOuter.Controls.Add(this.cardForm, 1, 0);

            // tlpForm inside card
            this.tlpForm.ColumnCount = 2; // Label + Inputs
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 480F));
            this.tlpForm.Location = new System.Drawing.Point(10, 10);
            this.tlpForm.Margin = new System.Windows.Forms.Padding(0);
            this.tlpForm.Name = "tlpForm";
            this.tlpForm.RowCount = 8;
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F)); // Location
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F)); // Category
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F)); // Description label
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F)); // Description
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F)); // Encourage
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F)); // Attachments
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F)); // Status + Progress
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F)); // Actions
            this.tlpForm.Size = new System.Drawing.Size(620, 324);
            this.cardForm.Controls.Add(this.tlpForm);

            // Location
            this.lblLocation.Text = "Location";
            this.lblLocation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLocation.AutoSize = true;
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.tlpForm.Controls.Add(this.lblLocation, 0, 0);

            this.txtLocation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtLocation.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtLocation.Size = new System.Drawing.Size(470, 25);
            this.tlpForm.Controls.Add(this.txtLocation, 1, 0);

            // Category
            this.lblCategory.Text = "Category";
            this.lblCategory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCategory.AutoSize = true;
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.tlpForm.Controls.Add(this.lblCategory, 0, 1);

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cmbCategory.Size = new System.Drawing.Size(240, 25);
            this.tlpForm.Controls.Add(this.cmbCategory, 1, 1);

            // Description
            this.lblDescription.Text = "Description";
            this.lblDescription.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.tlpForm.Controls.Add(this.lblDescription, 0, 2);

            this.rtbDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rtbDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.rtbDescription.Size = new System.Drawing.Size(470, 78);
            this.rtbDescription.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.tlpForm.Controls.Add(this.rtbDescription, 1, 3);

            // Encourage
            this.lblEncourage.Text = "—";
            this.lblEncourage.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEncourage.AutoSize = true;
            this.lblEncourage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tlpForm.Controls.Add(this.lblEncourage, 1, 4);

            // Attachments
            this.tlpAttach.ColumnCount = 2;
            this.tlpAttach.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpAttach.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 480F));
            this.tlpAttach.Dock = System.Windows.Forms.DockStyle.Fill;

            this.btnAttach.Text = "Attach media…";
            this.btnAttach.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAttach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttach.FlatAppearance.BorderSize = 0;
            this.btnAttach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnAttach.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnAttach.ForeColor = System.Drawing.Color.White;
            this.btnAttach.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnAttach.Size = new System.Drawing.Size(130, 28);
            this.tlpAttach.Controls.Add(this.btnAttach, 0, 0);

            this.lstMedia.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstMedia.Size = new System.Drawing.Size(470, 32);
            this.lstMedia.IntegralHeight = false;
            this.lstMedia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tlpAttach.Controls.Add(this.lstMedia, 1, 0);

            this.tlpForm.Controls.Add(this.tlpAttach, 0, 5);
            this.tlpForm.SetColumnSpan(this.tlpAttach, 2);

            // Status + Progress
            this.lblStatus.Text = "Status: —";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tlpForm.Controls.Add(this.lblStatus, 0, 6);

            this.progressBar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.progressBar.Margin = new System.Windows.Forms.Padding(4, 10, 4, 0);
            this.progressBar.Size = new System.Drawing.Size(470, 18);
            this.tlpForm.Controls.Add(this.progressBar, 1, 6);

            // Actions
            this.flpActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpActions.Anchor = System.Windows.Forms.AnchorStyles.Left;

            this.btnSubmit.Text = "Submit";
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnSubmit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Size = new System.Drawing.Size(140, 30);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);

            this.btnBack.Text = "Back to Main";
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnBack.Size = new System.Drawing.Size(140, 30);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);

            this.flpActions.Controls.Add(this.btnSubmit);
            this.flpActions.Controls.Add(this.btnBack);
            this.tlpForm.Controls.Add(this.flpActions, 1, 7);

            // errorProvider
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            // FormReportIssue
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this.ClientSize = new System.Drawing.Size(900, 598);
            this.Controls.Add(this.tlpOuter);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.statusMain);
            this.Controls.Add(this.menuMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MainMenuStrip = this.menuMain;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.Name = "FormReportIssue";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Report Issues";

            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.tlpOuter.ResumeLayout(false);
            this.cardForm.ResumeLayout(false);
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.tlpAttach.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
