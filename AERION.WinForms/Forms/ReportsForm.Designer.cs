#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (logo.Image != null) logo.Image.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
        this.content = new Panel();
        this.sidebar = new Panel();
        this.logo = new PictureBox();
        this.brandTitle = new Label();
        this.brandSubtitle = new Label();
        this.sidebarTopRule = new Panel();
        this.navDashboard = new Button();
        this.navAnalytics = new Button();
        this.navSales = new Button();
        this.navMaintenance = new Button();
        this.navCustomer = new Button();
        this.navReports = new Button();
        this.sidebarBottomRule = new Panel();
        this.logout = new Button();
        this.pageTitle = new Label();
        this.pageSubtitle = new Label();
        this.companyLabel = new Label();
        this.headerRule = new Panel();
        this.actions = new Panel();
        this.generate = new Button();
        this.export = new Button();
        this.status = new Label();
        this.panel1 = new Panel();
        this.label2 = new Label();
        this.total = new Label();
        this.panel3 = new Panel();
        this.label4 = new Label();
        this.topModel = new Label();
        this.panel5 = new Panel();
        this.label6 = new Label();
        this.region = new Label();
        this.panel7 = new Panel();
        this.label8 = new Label();
        this.attention = new Label();
        this.details = new Panel();
        this.label9 = new Label();
        this.report = new TextBox();
        this.content.SuspendLayout();
        this.sidebar.SuspendLayout();
        this.sidebarTopRule.SuspendLayout();
        this.sidebarBottomRule.SuspendLayout();
        this.headerRule.SuspendLayout();
        this.actions.SuspendLayout();
        this.panel1.SuspendLayout();
        this.panel3.SuspendLayout();
        this.panel5.SuspendLayout();
        this.panel7.SuspendLayout();
        this.details.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.logo).BeginInit();
        this.SuspendLayout();
        //
        // content
        //
        this.content.Name = "content";
        this.content.Dock = DockStyle.Fill;
        this.content.BackColor = Color.FromArgb(244, 247, 251);
        this.content.AutoScroll = true;
        this.content.TabIndex = 0;
        //
        // sidebar
        //
        this.sidebar.Name = "sidebar";
        this.sidebar.Dock = DockStyle.Left;
        this.sidebar.Size = new Size(230, 790);
        this.sidebar.BackColor = Color.FromArgb(7, 22, 41);
        this.sidebar.TabIndex = 1;
        //
        // logo
        //
        this.logo.Name = "logo";
        this.logo.Location = new Point(18, 27);
        this.logo.Size = new Size(47, 47);
        this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
        this.logo.SizeMode = PictureBoxSizeMode.Zoom;
        this.logo.TabStop = false;
        this.logo.TabIndex = 2;
        //
        // brandTitle
        //
        this.brandTitle.Name = "brandTitle";
        this.brandTitle.Location = new Point(70, 27);
        this.brandTitle.Size = new Size(147, 35);
        this.brandTitle.Text = "AERION";
        this.brandTitle.ForeColor = Color.White;
        this.brandTitle.Font = new Font("Manrope", 20F, FontStyle.Bold);
        this.brandTitle.TextAlign = ContentAlignment.MiddleLeft;
        this.brandTitle.AutoEllipsis = true;
        this.brandTitle.BackColor = Color.Transparent;
        this.brandTitle.TabIndex = 3;
        //
        // brandSubtitle
        //
        this.brandSubtitle.Name = "brandSubtitle";
        this.brandSubtitle.Location = new Point(72, 61);
        this.brandSubtitle.Size = new Size(148, 24);
        this.brandSubtitle.Text = "DRONE ANALYTICS";
        this.brandSubtitle.ForeColor = Color.FromArgb(169, 213, 242);
        this.brandSubtitle.Font = new Font("DM Sans", 8F, FontStyle.Regular);
        this.brandSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        this.brandSubtitle.AutoEllipsis = true;
        this.brandSubtitle.BackColor = Color.Transparent;
        this.brandSubtitle.TabIndex = 4;
        //
        // sidebarTopRule
        //
        this.sidebarTopRule.Name = "sidebarTopRule";
        this.sidebarTopRule.Location = new Point(25, 113);
        this.sidebarTopRule.Size = new Size(178, 1);
        this.sidebarTopRule.BackColor = Color.FromArgb(18, 59, 104);
        this.sidebarTopRule.TabIndex = 5;
        //
        // navDashboard
        //
        this.navDashboard.Name = "navDashboard";
        this.navDashboard.Location = new Point(18, 140);
        this.navDashboard.Size = new Size(196, 45);
        this.navDashboard.Text = "  Dashboard";
        this.navDashboard.BackColor = Color.FromArgb(7, 22, 41);
        this.navDashboard.ForeColor = Color.White;
        this.navDashboard.FlatStyle = FlatStyle.Flat;
        this.navDashboard.Cursor = Cursors.Hand;
        this.navDashboard.Font = new Font("Manrope", 10F, FontStyle.Regular);
        this.navDashboard.UseVisualStyleBackColor = false;
        this.navDashboard.TabStop = true;
        this.navDashboard.FlatAppearance.BorderSize = 0;
        this.navDashboard.TextAlign = ContentAlignment.MiddleLeft;
        this.navDashboard.TabIndex = 6;
        //
        // navAnalytics
        //
        this.navAnalytics.Name = "navAnalytics";
        this.navAnalytics.Location = new Point(18, 204);
        this.navAnalytics.Size = new Size(196, 45);
        this.navAnalytics.Text = "  Data Analytics";
        this.navAnalytics.BackColor = Color.FromArgb(7, 22, 41);
        this.navAnalytics.ForeColor = Color.White;
        this.navAnalytics.FlatStyle = FlatStyle.Flat;
        this.navAnalytics.Cursor = Cursors.Hand;
        this.navAnalytics.Font = new Font("Manrope", 10F, FontStyle.Regular);
        this.navAnalytics.UseVisualStyleBackColor = false;
        this.navAnalytics.TabStop = true;
        this.navAnalytics.FlatAppearance.BorderSize = 0;
        this.navAnalytics.TextAlign = ContentAlignment.MiddleLeft;
        this.navAnalytics.TabIndex = 7;
        //
        // navSales
        //
        this.navSales.Name = "navSales";
        this.navSales.Location = new Point(18, 268);
        this.navSales.Size = new Size(196, 45);
        this.navSales.Text = "  Sales Prediction";
        this.navSales.BackColor = Color.FromArgb(7, 22, 41);
        this.navSales.ForeColor = Color.White;
        this.navSales.FlatStyle = FlatStyle.Flat;
        this.navSales.Cursor = Cursors.Hand;
        this.navSales.Font = new Font("Manrope", 10F, FontStyle.Regular);
        this.navSales.UseVisualStyleBackColor = false;
        this.navSales.TabStop = true;
        this.navSales.FlatAppearance.BorderSize = 0;
        this.navSales.TextAlign = ContentAlignment.MiddleLeft;
        this.navSales.TabIndex = 8;
        //
        // navMaintenance
        //
        this.navMaintenance.Name = "navMaintenance";
        this.navMaintenance.Location = new Point(18, 332);
        this.navMaintenance.Size = new Size(196, 45);
        this.navMaintenance.Text = "  Maintenance";
        this.navMaintenance.BackColor = Color.FromArgb(7, 22, 41);
        this.navMaintenance.ForeColor = Color.White;
        this.navMaintenance.FlatStyle = FlatStyle.Flat;
        this.navMaintenance.Cursor = Cursors.Hand;
        this.navMaintenance.Font = new Font("Manrope", 10F, FontStyle.Regular);
        this.navMaintenance.UseVisualStyleBackColor = false;
        this.navMaintenance.TabStop = true;
        this.navMaintenance.FlatAppearance.BorderSize = 0;
        this.navMaintenance.TextAlign = ContentAlignment.MiddleLeft;
        this.navMaintenance.TabIndex = 9;
        //
        // navCustomer
        //
        this.navCustomer.Name = "navCustomer";
        this.navCustomer.Location = new Point(18, 396);
        this.navCustomer.Size = new Size(196, 45);
        this.navCustomer.Text = "  Customer Insights";
        this.navCustomer.BackColor = Color.FromArgb(7, 22, 41);
        this.navCustomer.ForeColor = Color.White;
        this.navCustomer.FlatStyle = FlatStyle.Flat;
        this.navCustomer.Cursor = Cursors.Hand;
        this.navCustomer.Font = new Font("Manrope", 10F, FontStyle.Regular);
        this.navCustomer.UseVisualStyleBackColor = false;
        this.navCustomer.TabStop = true;
        this.navCustomer.FlatAppearance.BorderSize = 0;
        this.navCustomer.TextAlign = ContentAlignment.MiddleLeft;
        this.navCustomer.TabIndex = 10;
        //
        // navReports
        //
        this.navReports.Name = "navReports";
        this.navReports.Location = new Point(18, 460);
        this.navReports.Size = new Size(196, 45);
        this.navReports.Text = "  Reports";
        this.navReports.BackColor = Color.FromArgb(57, 118, 168);
        this.navReports.ForeColor = Color.White;
        this.navReports.FlatStyle = FlatStyle.Flat;
        this.navReports.Cursor = Cursors.Hand;
        this.navReports.Font = new Font("Manrope", 10F, FontStyle.Bold);
        this.navReports.UseVisualStyleBackColor = false;
        this.navReports.TabStop = true;
        this.navReports.FlatAppearance.BorderSize = 0;
        this.navReports.TextAlign = ContentAlignment.MiddleLeft;
        this.navReports.TabIndex = 11;
        //
        // sidebarBottomRule
        //
        this.sidebarBottomRule.Name = "sidebarBottomRule";
        this.sidebarBottomRule.Location = new Point(25, 700);
        this.sidebarBottomRule.Size = new Size(178, 1);
        this.sidebarBottomRule.BackColor = Color.FromArgb(18, 59, 104);
        this.sidebarBottomRule.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        this.sidebarBottomRule.TabIndex = 12;
        //
        // logout
        //
        this.logout.Name = "logout";
        this.logout.Location = new Point(18, 713);
        this.logout.Size = new Size(196, 43);
        this.logout.Text = "  Log Out";
        this.logout.BackColor = Color.FromArgb(7, 22, 41);
        this.logout.ForeColor = Color.White;
        this.logout.FlatStyle = FlatStyle.Flat;
        this.logout.Cursor = Cursors.Hand;
        this.logout.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.logout.UseVisualStyleBackColor = false;
        this.logout.TabStop = true;
        this.logout.FlatAppearance.BorderSize = 0;
        this.logout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        this.logout.TextAlign = ContentAlignment.MiddleLeft;
        this.logout.TabIndex = 13;
        //
        // pageTitle
        //
        this.pageTitle.Name = "pageTitle";
        this.pageTitle.Location = new Point(26, 23);
        this.pageTitle.Size = new Size(760, 43);
        this.pageTitle.Text = "Analytics Reports";
        this.pageTitle.ForeColor = Color.FromArgb(7, 22, 41);
        this.pageTitle.Font = new Font("Manrope", 23F, FontStyle.Bold);
        this.pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        this.pageTitle.AutoEllipsis = true;
        this.pageTitle.BackColor = Color.Transparent;
        this.pageTitle.TabIndex = 14;
        //
        // pageSubtitle
        //
        this.pageSubtitle.Name = "pageSubtitle";
        this.pageSubtitle.Location = new Point(27, 68);
        this.pageSubtitle.Size = new Size(775, 27);
        this.pageSubtitle.Text = "Sales, customer and maintenance information for management";
        this.pageSubtitle.ForeColor = Color.FromArgb(99, 116, 139);
        this.pageSubtitle.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.pageSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        this.pageSubtitle.AutoEllipsis = true;
        this.pageSubtitle.BackColor = Color.Transparent;
        this.pageSubtitle.TabIndex = 15;
        //
        // companyLabel
        //
        this.companyLabel.Name = "companyLabel";
        this.companyLabel.Location = new Point(792, 32);
        this.companyLabel.Size = new Size(232, 20);
        this.companyLabel.Text = "PERCEPTONER DEFENCE SYSTEMS";
        this.companyLabel.ForeColor = Color.FromArgb(57, 118, 168);
        this.companyLabel.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.companyLabel.TextAlign = ContentAlignment.MiddleLeft;
        this.companyLabel.AutoEllipsis = true;
        this.companyLabel.BackColor = Color.Transparent;
        this.companyLabel.TabIndex = 16;
        //
        // headerRule
        //
        this.headerRule.Name = "headerRule";
        this.headerRule.Location = new Point(26, 104);
        this.headerRule.Size = new Size(990, 1);
        this.headerRule.BackColor = Color.FromArgb(229, 231, 235);
        this.headerRule.TabIndex = 17;
        //
        // actions
        //
        this.actions.Name = "actions";
        this.actions.Location = new Point(26, 129);
        this.actions.Size = new Size(990, 66);
        this.actions.BackColor = Color.White;
        this.actions.TabIndex = 18;
        //
        // generate
        //
        this.generate.Name = "generate";
        this.generate.Location = new Point(649, 12);
        this.generate.Size = new Size(170, 41);
        this.generate.Text = "Generate Report";
        this.generate.BackColor = Color.FromArgb(57, 118, 168);
        this.generate.ForeColor = Color.White;
        this.generate.FlatStyle = FlatStyle.Flat;
        this.generate.Cursor = Cursors.Hand;
        this.generate.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.generate.UseVisualStyleBackColor = false;
        this.generate.TabStop = true;
        this.generate.FlatAppearance.BorderSize = 0;
        this.generate.TabIndex = 19;
        //
        // export
        //
        this.export.Name = "export";
        this.export.Location = new Point(830, 12);
        this.export.Size = new Size(144, 41);
        this.export.Text = "Export Report";
        this.export.BackColor = Color.FromArgb(18, 59, 104);
        this.export.ForeColor = Color.White;
        this.export.FlatStyle = FlatStyle.Flat;
        this.export.Cursor = Cursors.Hand;
        this.export.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.export.UseVisualStyleBackColor = false;
        this.export.TabStop = true;
        this.export.FlatAppearance.BorderSize = 0;
        this.export.TabIndex = 20;
        //
        // status
        //
        this.status.Name = "status";
        this.status.Location = new Point(17, 15);
        this.status.Size = new Size(619, 38);
        this.status.Text = "";
        this.status.ForeColor = Color.FromArgb(99, 116, 139);
        this.status.Font = new Font("DM Sans", 10F, FontStyle.Regular);
        this.status.TextAlign = ContentAlignment.MiddleLeft;
        this.status.AutoEllipsis = true;
        this.status.BackColor = Color.Transparent;
        this.status.TabIndex = 21;
        //
        // panel1
        //
        this.panel1.Name = "panel1";
        this.panel1.Location = new Point(26, 212);
        this.panel1.Size = new Size(237, 107);
        this.panel1.BackColor = Color.White;
        this.panel1.TabIndex = 22;
        //
        // label2
        //
        this.label2.Name = "label2";
        this.label2.Location = new Point(16, 9);
        this.label2.Size = new Size(207, 28);
        this.label2.Text = "TOTAL SALES VOLUME";
        this.label2.ForeColor = Color.FromArgb(99, 116, 139);
        this.label2.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label2.TextAlign = ContentAlignment.MiddleLeft;
        this.label2.AutoEllipsis = true;
        this.label2.BackColor = Color.Transparent;
        this.label2.TabIndex = 23;
        //
        // total
        //
        this.total.Name = "total";
        this.total.Location = new Point(16, 43);
        this.total.Size = new Size(209, 48);
        this.total.Text = "";
        this.total.ForeColor = Color.FromArgb(7, 22, 41);
        this.total.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.total.TextAlign = ContentAlignment.MiddleLeft;
        this.total.AutoEllipsis = true;
        this.total.BackColor = Color.Transparent;
        this.total.TabIndex = 24;
        //
        // panel3
        //
        this.panel3.Name = "panel3";
        this.panel3.Location = new Point(277, 212);
        this.panel3.Size = new Size(237, 107);
        this.panel3.BackColor = Color.White;
        this.panel3.TabIndex = 25;
        //
        // label4
        //
        this.label4.Name = "label4";
        this.label4.Location = new Point(16, 9);
        this.label4.Size = new Size(207, 28);
        this.label4.Text = "TOP DRONE MODEL";
        this.label4.ForeColor = Color.FromArgb(99, 116, 139);
        this.label4.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label4.TextAlign = ContentAlignment.MiddleLeft;
        this.label4.AutoEllipsis = true;
        this.label4.BackColor = Color.Transparent;
        this.label4.TabIndex = 26;
        //
        // topModel
        //
        this.topModel.Name = "topModel";
        this.topModel.Location = new Point(16, 43);
        this.topModel.Size = new Size(209, 48);
        this.topModel.Text = "";
        this.topModel.ForeColor = Color.FromArgb(7, 22, 41);
        this.topModel.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.topModel.TextAlign = ContentAlignment.MiddleLeft;
        this.topModel.AutoEllipsis = true;
        this.topModel.BackColor = Color.Transparent;
        this.topModel.TabIndex = 27;
        //
        // panel5
        //
        this.panel5.Name = "panel5";
        this.panel5.Location = new Point(528, 212);
        this.panel5.Size = new Size(237, 107);
        this.panel5.BackColor = Color.White;
        this.panel5.TabIndex = 28;
        //
        // label6
        //
        this.label6.Name = "label6";
        this.label6.Location = new Point(16, 9);
        this.label6.Size = new Size(207, 28);
        this.label6.Text = "TOP SALES REGION";
        this.label6.ForeColor = Color.FromArgb(99, 116, 139);
        this.label6.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label6.TextAlign = ContentAlignment.MiddleLeft;
        this.label6.AutoEllipsis = true;
        this.label6.BackColor = Color.Transparent;
        this.label6.TabIndex = 29;
        //
        // region
        //
        this.region.Name = "region";
        this.region.Location = new Point(16, 43);
        this.region.Size = new Size(209, 48);
        this.region.Text = "";
        this.region.ForeColor = Color.FromArgb(7, 22, 41);
        this.region.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.region.TextAlign = ContentAlignment.MiddleLeft;
        this.region.AutoEllipsis = true;
        this.region.BackColor = Color.Transparent;
        this.region.TabIndex = 30;
        //
        // panel7
        //
        this.panel7.Name = "panel7";
        this.panel7.Location = new Point(779, 212);
        this.panel7.Size = new Size(237, 107);
        this.panel7.BackColor = Color.White;
        this.panel7.TabIndex = 31;
        //
        // label8
        //
        this.label8.Name = "label8";
        this.label8.Location = new Point(16, 9);
        this.label8.Size = new Size(207, 28);
        this.label8.Text = "HIGH ATTENTION";
        this.label8.ForeColor = Color.FromArgb(99, 116, 139);
        this.label8.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label8.TextAlign = ContentAlignment.MiddleLeft;
        this.label8.AutoEllipsis = true;
        this.label8.BackColor = Color.Transparent;
        this.label8.TabIndex = 32;
        //
        // attention
        //
        this.attention.Name = "attention";
        this.attention.Location = new Point(16, 43);
        this.attention.Size = new Size(209, 48);
        this.attention.Text = "";
        this.attention.ForeColor = Color.FromArgb(7, 22, 41);
        this.attention.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.attention.TextAlign = ContentAlignment.MiddleLeft;
        this.attention.AutoEllipsis = true;
        this.attention.BackColor = Color.Transparent;
        this.attention.TabIndex = 33;
        //
        // details
        //
        this.details.Name = "details";
        this.details.Location = new Point(26, 335);
        this.details.Size = new Size(990, 437);
        this.details.BackColor = Color.White;
        this.details.TabIndex = 34;
        //
        // label9
        //
        this.label9.Name = "label9";
        this.label9.Location = new Point(18, 10);
        this.label9.Size = new Size(954, 30);
        this.label9.Text = "Analytics Summary and Recommendations";
        this.label9.ForeColor = Color.FromArgb(7, 22, 41);
        this.label9.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label9.TextAlign = ContentAlignment.MiddleLeft;
        this.label9.AutoEllipsis = true;
        this.label9.BackColor = Color.Transparent;
        this.label9.TabIndex = 35;
        //
        // report
        //
        this.report.Name = "report";
        this.report.Location = new Point(19, 46);
        this.report.Size = new Size(948, 372);
        this.report.Multiline = true;
        this.report.ScrollBars = ScrollBars.Vertical;
        this.report.ReadOnly = true;
        this.report.BorderStyle = BorderStyle.None;
        this.report.BackColor = Color.White;
        this.report.ForeColor = Color.FromArgb(17, 24, 39);
        this.report.Font = new Font("Consolas", 10.4f);
        this.report.TabIndex = 36;
        this.Controls.Add(this.content);
        this.Controls.Add(this.sidebar);
        this.sidebar.Controls.Add(this.logo);
        this.sidebar.Controls.Add(this.brandTitle);
        this.sidebar.Controls.Add(this.brandSubtitle);
        this.sidebar.Controls.Add(this.sidebarTopRule);
        this.sidebar.Controls.Add(this.navDashboard);
        this.sidebar.Controls.Add(this.navAnalytics);
        this.sidebar.Controls.Add(this.navSales);
        this.sidebar.Controls.Add(this.navMaintenance);
        this.sidebar.Controls.Add(this.navCustomer);
        this.sidebar.Controls.Add(this.navReports);
        this.sidebar.Controls.Add(this.sidebarBottomRule);
        this.sidebar.Controls.Add(this.logout);
        this.content.Controls.Add(this.pageTitle);
        this.content.Controls.Add(this.pageSubtitle);
        this.content.Controls.Add(this.companyLabel);
        this.content.Controls.Add(this.headerRule);
        this.content.Controls.Add(this.actions);
        this.content.Controls.Add(this.panel1);
        this.content.Controls.Add(this.panel3);
        this.content.Controls.Add(this.panel5);
        this.content.Controls.Add(this.panel7);
        this.content.Controls.Add(this.details);
        this.actions.Controls.Add(this.generate);
        this.actions.Controls.Add(this.export);
        this.actions.Controls.Add(this.status);
        this.panel1.Controls.Add(this.label2);
        this.panel1.Controls.Add(this.total);
        this.panel3.Controls.Add(this.label4);
        this.panel3.Controls.Add(this.topModel);
        this.panel5.Controls.Add(this.label6);
        this.panel5.Controls.Add(this.region);
        this.panel7.Controls.Add(this.label8);
        this.panel7.Controls.Add(this.attention);
        this.details.Controls.Add(this.label9);
        this.details.Controls.Add(this.report);
        //
        // ReportsForm
        //
        this.Name = "ReportsForm";
        this.Text = "AERION | Analytics Reports";
        this.ClientSize = new Size(1280, 790);
        this.MinimumSize = new Size(1120, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 247, 251);
        this.Font = new Font("Manrope", 10F);
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        ((System.ComponentModel.ISupportInitialize)this.logo).EndInit();
        this.details.ResumeLayout(false);
        this.details.PerformLayout();
        this.panel7.ResumeLayout(false);
        this.panel7.PerformLayout();
        this.panel5.ResumeLayout(false);
        this.panel5.PerformLayout();
        this.panel3.ResumeLayout(false);
        this.panel3.PerformLayout();
        this.panel1.ResumeLayout(false);
        this.panel1.PerformLayout();
        this.actions.ResumeLayout(false);
        this.actions.PerformLayout();
        this.headerRule.ResumeLayout(false);
        this.headerRule.PerformLayout();
        this.sidebarBottomRule.ResumeLayout(false);
        this.sidebarBottomRule.PerformLayout();
        this.sidebarTopRule.ResumeLayout(false);
        this.sidebarTopRule.PerformLayout();
        this.sidebar.ResumeLayout(false);
        this.sidebar.PerformLayout();
        this.content.ResumeLayout(false);
        this.content.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Panel content;
    private Panel sidebar;
    private PictureBox logo;
    private Label brandTitle;
    private Label brandSubtitle;
    private Panel sidebarTopRule;
    private Button navDashboard;
    private Button navAnalytics;
    private Button navSales;
    private Button navMaintenance;
    private Button navCustomer;
    private Button navReports;
    private Panel sidebarBottomRule;
    private Button logout;
    private Label pageTitle;
    private Label pageSubtitle;
    private Label companyLabel;
    private Panel headerRule;
    private Panel actions;
    private Button generate;
    private Button export;
    private Label status;
    private Panel panel1;
    private Label label2;
    private Label total;
    private Panel panel3;
    private Label label4;
    private Label topModel;
    private Panel panel5;
    private Label label6;
    private Label region;
    private Panel panel7;
    private Label label8;
    private Label attention;
    private Panel details;
    private Label label9;
    private TextBox report;
}
