#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class CustomerForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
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
        this.input = new Panel();
        this.label1 = new Label();
        this.label2 = new Label();
        this.rating = new NumericUpDown();
        this.analyse = new Button();
        this.result = new Panel();
        this.label3 = new Label();
        this.segment = new Label();
        this.description = new Label();
        this.segmentCount = new Label();
        this.distribution = new Panel();
        this.label4 = new Label();
        this.chart = new GraphPanel();
        this.details = new Panel();
        this.label5 = new Label();
        this.label6 = new Label();
        this.label7 = new Label();
        this.label8 = new Label();
        this.content.SuspendLayout();
        this.sidebar.SuspendLayout();
        this.sidebarTopRule.SuspendLayout();
        this.sidebarBottomRule.SuspendLayout();
        this.headerRule.SuspendLayout();
        this.input.SuspendLayout();
        this.result.SuspendLayout();
        this.distribution.SuspendLayout();
        this.details.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.logo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.rating).BeginInit();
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
        this.navCustomer.BackColor = Color.FromArgb(57, 118, 168);
        this.navCustomer.ForeColor = Color.White;
        this.navCustomer.FlatStyle = FlatStyle.Flat;
        this.navCustomer.Cursor = Cursors.Hand;
        this.navCustomer.Font = new Font("Manrope", 10F, FontStyle.Bold);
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
        this.navReports.BackColor = Color.FromArgb(7, 22, 41);
        this.navReports.ForeColor = Color.White;
        this.navReports.FlatStyle = FlatStyle.Flat;
        this.navReports.Cursor = Cursors.Hand;
        this.navReports.Font = new Font("Manrope", 10F, FontStyle.Regular);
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
        this.pageTitle.Text = "Customer Insights";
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
        this.pageSubtitle.Text = "Explore customer ratings and satisfaction segments";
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
        // input
        //
        this.input.Name = "input";
        this.input.Location = new Point(26, 135);
        this.input.Size = new Size(464, 252);
        this.input.BackColor = Color.White;
        this.input.TabIndex = 18;
        //
        // label1
        //
        this.label1.Name = "label1";
        this.label1.Location = new Point(18, 10);
        this.label1.Size = new Size(428, 30);
        this.label1.Text = "Customer Rating";
        this.label1.ForeColor = Color.FromArgb(7, 22, 41);
        this.label1.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label1.TextAlign = ContentAlignment.MiddleLeft;
        this.label1.AutoEllipsis = true;
        this.label1.BackColor = Color.Transparent;
        this.label1.TabIndex = 19;
        //
        // label2
        //
        this.label2.Name = "label2";
        this.label2.Location = new Point(20, 57);
        this.label2.Size = new Size(414, 23);
        this.label2.Text = "Customer Rating (1.0 to 5.0)";
        this.label2.ForeColor = Color.FromArgb(99, 116, 139);
        this.label2.Font = new Font("Manrope", 10F, FontStyle.Bold);
        this.label2.TextAlign = ContentAlignment.MiddleLeft;
        this.label2.AutoEllipsis = true;
        this.label2.BackColor = Color.Transparent;
        this.label2.TabIndex = 20;
        //
        // rating
        //
        this.rating.Name = "rating";
        this.rating.Location = new Point(20, 93);
        this.rating.Size = new Size(418, 28);
        this.rating.Maximum = 5M;
        this.rating.Minimum = 1M;
        this.rating.DecimalPlaces = 1;
        this.rating.Increment = 0.1M;
        this.rating.Value = 4.6M;
        this.rating.Font = new Font("Manrope", 10F);
        this.rating.BackColor = Color.White;
        this.rating.ForeColor = Color.FromArgb(17, 24, 39);
        this.rating.TabIndex = 21;
        //
        // analyse
        //
        this.analyse.Name = "analyse";
        this.analyse.Location = new Point(20, 160);
        this.analyse.Size = new Size(418, 44);
        this.analyse.Text = "Analyse Customer";
        this.analyse.BackColor = Color.FromArgb(57, 118, 168);
        this.analyse.ForeColor = Color.White;
        this.analyse.FlatStyle = FlatStyle.Flat;
        this.analyse.Cursor = Cursors.Hand;
        this.analyse.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.analyse.UseVisualStyleBackColor = false;
        this.analyse.TabStop = true;
        this.analyse.FlatAppearance.BorderSize = 0;
        this.analyse.TabIndex = 22;
        //
        // result
        //
        this.result.Name = "result";
        this.result.Location = new Point(508, 135);
        this.result.Size = new Size(508, 252);
        this.result.BackColor = Color.White;
        this.result.TabIndex = 23;
        //
        // label3
        //
        this.label3.Name = "label3";
        this.label3.Location = new Point(18, 10);
        this.label3.Size = new Size(472, 30);
        this.label3.Text = "Customer Segment";
        this.label3.ForeColor = Color.FromArgb(7, 22, 41);
        this.label3.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label3.TextAlign = ContentAlignment.MiddleLeft;
        this.label3.AutoEllipsis = true;
        this.label3.BackColor = Color.Transparent;
        this.label3.TabIndex = 24;
        //
        // segment
        //
        this.segment.Name = "segment";
        this.segment.Location = new Point(20, 65);
        this.segment.Size = new Size(470, 49);
        this.segment.Text = "Awaiting rating";
        this.segment.ForeColor = Color.FromArgb(7, 22, 41);
        this.segment.Font = new Font("Manrope", 26F, FontStyle.Bold);
        this.segment.TextAlign = ContentAlignment.MiddleLeft;
        this.segment.AutoEllipsis = true;
        this.segment.BackColor = Color.Transparent;
        this.segment.TabIndex = 25;
        //
        // description
        //
        this.description.Name = "description";
        this.description.Location = new Point(21, 121);
        this.description.Size = new Size(468, 42);
        this.description.Text = "Rating-based customer segmentation";
        this.description.ForeColor = Color.FromArgb(18, 59, 104);
        this.description.Font = new Font("DM Sans", 11F, FontStyle.Regular);
        this.description.TextAlign = ContentAlignment.MiddleLeft;
        this.description.AutoEllipsis = true;
        this.description.BackColor = Color.Transparent;
        this.description.TabIndex = 26;
        //
        // segmentCount
        //
        this.segmentCount.Name = "segmentCount";
        this.segmentCount.Location = new Point(21, 175);
        this.segmentCount.Size = new Size(468, 30);
        this.segmentCount.Text = "";
        this.segmentCount.ForeColor = Color.FromArgb(99, 116, 139);
        this.segmentCount.Font = new Font("DM Sans", 10F, FontStyle.Regular);
        this.segmentCount.TextAlign = ContentAlignment.MiddleLeft;
        this.segmentCount.AutoEllipsis = true;
        this.segmentCount.BackColor = Color.Transparent;
        this.segmentCount.TabIndex = 27;
        //
        // distribution
        //
        this.distribution.Name = "distribution";
        this.distribution.Location = new Point(26, 405);
        this.distribution.Size = new Size(990, 315);
        this.distribution.BackColor = Color.White;
        this.distribution.TabIndex = 28;
        //
        // label4
        //
        this.label4.Name = "label4";
        this.label4.Location = new Point(18, 10);
        this.label4.Size = new Size(954, 30);
        this.label4.Text = "Customer Segment Distribution";
        this.label4.ForeColor = Color.FromArgb(7, 22, 41);
        this.label4.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label4.TextAlign = ContentAlignment.MiddleLeft;
        this.label4.AutoEllipsis = true;
        this.label4.BackColor = Color.Transparent;
        this.label4.TabIndex = 29;
        //
        // chart
        //
        this.chart.Name = "chart";
        this.chart.Location = new Point(15, 47);
        this.chart.Size = new Size(960, 251);
        this.chart.TabIndex = 30;
        //
        // details
        //
        this.details.Name = "details";
        this.details.Location = new Point(26, 739);
        this.details.Size = new Size(990, 151);
        this.details.BackColor = Color.White;
        this.details.TabIndex = 31;
        //
        // label5
        //
        this.label5.Name = "label5";
        this.label5.Location = new Point(18, 10);
        this.label5.Size = new Size(954, 30);
        this.label5.Text = "Customer Satisfaction Categories";
        this.label5.ForeColor = Color.FromArgb(7, 22, 41);
        this.label5.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label5.TextAlign = ContentAlignment.MiddleLeft;
        this.label5.AutoEllipsis = true;
        this.label5.BackColor = Color.Transparent;
        this.label5.TabIndex = 32;
        //
        // label6
        //
        this.label6.Name = "label6";
        this.label6.Location = new Point(20, 51);
        this.label6.Size = new Size(290, 34);
        this.label6.Text = "Needs Attention: Below 4.4";
        this.label6.ForeColor = Color.FromArgb(18, 59, 104);
        this.label6.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label6.TextAlign = ContentAlignment.MiddleLeft;
        this.label6.AutoEllipsis = true;
        this.label6.BackColor = Color.Transparent;
        this.label6.TabIndex = 33;
        //
        // label7
        //
        this.label7.Name = "label7";
        this.label7.Location = new Point(345, 51);
        this.label7.Size = new Size(275, 34);
        this.label7.Text = "Satisfied: 4.4 to 4.6";
        this.label7.ForeColor = Color.FromArgb(18, 59, 104);
        this.label7.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label7.TextAlign = ContentAlignment.MiddleLeft;
        this.label7.AutoEllipsis = true;
        this.label7.BackColor = Color.Transparent;
        this.label7.TabIndex = 34;
        //
        // label8
        //
        this.label8.Name = "label8";
        this.label8.Location = new Point(663, 51);
        this.label8.Size = new Size(306, 34);
        this.label8.Text = "Highly Satisfied: 4.7 or above";
        this.label8.ForeColor = Color.FromArgb(18, 59, 104);
        this.label8.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label8.TextAlign = ContentAlignment.MiddleLeft;
        this.label8.AutoEllipsis = true;
        this.label8.BackColor = Color.Transparent;
        this.label8.TabIndex = 35;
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
        this.content.Controls.Add(this.input);
        this.content.Controls.Add(this.result);
        this.content.Controls.Add(this.distribution);
        this.content.Controls.Add(this.details);
        this.input.Controls.Add(this.label1);
        this.input.Controls.Add(this.label2);
        this.input.Controls.Add(this.rating);
        this.input.Controls.Add(this.analyse);
        this.result.Controls.Add(this.label3);
        this.result.Controls.Add(this.segment);
        this.result.Controls.Add(this.description);
        this.result.Controls.Add(this.segmentCount);
        this.distribution.Controls.Add(this.label4);
        this.distribution.Controls.Add(this.chart);
        this.details.Controls.Add(this.label5);
        this.details.Controls.Add(this.label6);
        this.details.Controls.Add(this.label7);
        this.details.Controls.Add(this.label8);
        //
        // CustomerForm
        //
        this.Name = "CustomerForm";
        this.Text = "AERION | Customer Insights";
        this.ClientSize = new Size(1280, 790);
        this.MinimumSize = new Size(1120, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 247, 251);
        this.Font = new Font("Manrope", 10F);
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        ((System.ComponentModel.ISupportInitialize)this.logo).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.rating).EndInit();
        this.details.ResumeLayout(false);
        this.details.PerformLayout();
        this.distribution.ResumeLayout(false);
        this.distribution.PerformLayout();
        this.result.ResumeLayout(false);
        this.result.PerformLayout();
        this.input.ResumeLayout(false);
        this.input.PerformLayout();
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
    private Panel input;
    private Label label1;
    private Label label2;
    private NumericUpDown rating;
    private Button analyse;
    private Panel result;
    private Label label3;
    private Label segment;
    private Label description;
    private Label segmentCount;
    private Panel distribution;
    private Label label4;
    private GraphPanel chart;
    private Panel details;
    private Label label5;
    private Label label6;
    private Label label7;
    private Label label8;
}
