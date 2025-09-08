using MunicipalServicesApp.Controls;

namespace MunicipalServicesApp.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        internal System.Windows.Forms.ToolStripMenuItem fullScreenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.StatusStrip statusMain;
        internal System.Windows.Forms.ToolStripStatusLabel statusLabel;

        private System.Windows.Forms.TableLayoutPanel tlpButtons;
        private RoundedButton btnReport;
        private RoundedButton btnEvents;
        private RoundedButton btnStatus;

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

            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

            this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnReport = new RoundedButton();
            this.btnEvents = new RoundedButton();
            this.btnStatus = new RoundedButton();

            this.menuMain.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.tlpButtons.SuspendLayout();
            this.SuspendLayout();

            // Menu
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.fileToolStripMenuItem, this.viewToolStripMenuItem, this.helpToolStripMenuItem});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Size = new System.Drawing.Size(720, 24);
            this.menuMain.TabIndex = 0;

            this.fileToolStripMenuItem.Text = "&File";
            this.exitToolStripMenuItem.Text = "E&xit";
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.exitToolStripMenuItem });

            this.viewToolStripMenuItem.Text = "&View";
            this.fullScreenToolStripMenuItem.Text = "&Full Screen\tF11";
            this.fullScreenToolStripMenuItem.CheckOnClick = true;
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.fullScreenToolStripMenuItem });

            this.helpToolStripMenuItem.Text = "&Help";
            this.aboutToolStripMenuItem.Text = "&About";
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.aboutToolStripMenuItem });

            // Header
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 24);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(720, 64);
            this.headerPanel.TabIndex = 1;

            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(16, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(494, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Municipal Services — Citizen Engagement App";

            // Status bar
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.statusLabel });
            this.statusMain.Location = new System.Drawing.Point(0, 496);
            this.statusMain.Name = "statusMain";
            this.statusMain.Size = new System.Drawing.Size(720, 22);
            this.statusMain.TabIndex = 3;
            this.statusLabel.Text = "Ready";

            // Buttons table
            this.tlpButtons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                                    | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpButtons.AutoSize = true;
            this.tlpButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpButtons.ColumnCount = 1;
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtons.Location = new System.Drawing.Point(24, 108);
            this.tlpButtons.Name = "tlpButtons";
            this.tlpButtons.Padding = new System.Windows.Forms.Padding(24, 12, 24, 24); // runtime will bump bottom padding
            this.tlpButtons.RowCount = 3;
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpButtons.Size = new System.Drawing.Size(672, 210);
            this.tlpButtons.TabIndex = 2;

            // Rounded buttons
            // Report
            this.btnReport.Text = "Report Issues";
            this.btnReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReport.CornerRadius = 10;
            this.btnReport.FillColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnReport.HoverColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnReport.PressedColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnReport.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.tlpButtons.Controls.Add(this.btnReport, 0, 0);

            // Events (disabled)
            this.btnEvents.Text = "Local Events  Announcements";
            this.btnEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEvents.CornerRadius = 10;
            this.btnEvents.Enabled = false;
            this.btnEvents.FillColorDisabled = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnEvents.ForeColorDisabled = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnEvents.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.tlpButtons.Controls.Add(this.btnEvents, 0, 1);

            // Status (disabled)
            this.btnStatus.Text = "Service Request Status";
            this.btnStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStatus.CornerRadius = 10;
            this.btnStatus.Enabled = false;
            this.btnStatus.FillColorDisabled = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnStatus.ForeColorDisabled = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnStatus.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.tlpButtons.Controls.Add(this.btnStatus, 0, 2);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 253, 255);
            this.ClientSize = new System.Drawing.Size(720, 518);
            this.Controls.Add(this.tlpButtons);
            this.Controls.Add(this.statusMain);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.menuMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MainMenuStrip = this.menuMain;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(680, 480);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Municipal Services — Main Menu";

            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.tlpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
