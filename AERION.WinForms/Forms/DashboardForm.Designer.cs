#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class DashboardForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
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
        this.banner = new Panel();
        this.label1 = new Label();
        this.status = new Label();
        this.upload = new Button();
        this.panel2 = new Panel();
        this.label3 = new Label();
        this.sales = new Label();
        this.panel4 = new Panel();
        this.label5 = new Label();
        this.rating = new Label();
        this.panel6 = new Panel();
        this.label7 = new Label();
        this.records = new Label();
        this.panel8 = new Panel();
        this.label9 = new Label();
        this.models = new Label();
        this.a = new Panel();
        this.label10 = new Label();
        this.modelChart = new GraphPanel();
        this.b = new Panel();
        this.label11 = new Label();
        this.trendChart = new GraphPanel();
        this.c = new Panel();
        this.label12 = new Label();
        this.regionChart = new GraphPanel();
        this.d = new Panel();
        this.label13 = new Label();
        this.salesButton = new Button();
        this.maintenanceButton = new Button();
        this.customerButton = new Button();
        this.reportsButton = new Button();
        this.content.SuspendLayout();
        this.sidebar.SuspendLayout();
        this.sidebarTopRule.SuspendLayout();
        this.sidebarBottomRule.SuspendLayout();
        this.headerRule.SuspendLayout();
        this.banner.SuspendLayout();
        this.panel2.SuspendLayout();
        this.panel4.SuspendLayout();
        this.panel6.SuspendLayout();
        this.panel8.SuspendLayout();
        this.a.SuspendLayout();
        this.b.SuspendLayout();
        this.c.SuspendLayout();
        this.d.SuspendLayout();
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
        this.navDashboard.BackColor = Color.FromArgb(57, 118, 168);
        this.navDashboard.ForeColor = Color.White;
        this.navDashboard.FlatStyle = FlatStyle.Flat;
        this.navDashboard.Cursor = Cursors.Hand;
        this.navDashboard.Font = new Font("Manrope", 10F, FontStyle.Bold);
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
        this.pageTitle.Text = "Dashboard";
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
        this.pageSubtitle.Text = "Overview of drone sales and operational performance";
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
        // banner
        //
        this.banner.Name = "banner";
        this.banner.Location = new Point(26, 125);
        this.banner.Size = new Size(990, 73);
        this.banner.BackColor = Color.White;
        this.banner.TabIndex = 18;
        //
        // label1
        //
        this.label1.Name = "label1";
        this.label1.Location = new Point(18, 10);
        this.label1.Size = new Size(600, 27);
        this.label1.Text = "Drone sales dataset";
        this.label1.ForeColor = Color.FromArgb(7, 22, 41);
        this.label1.Font = new Font("Manrope", 12F, FontStyle.Bold);
        this.label1.TextAlign = ContentAlignment.MiddleLeft;
        this.label1.AutoEllipsis = true;
        this.label1.BackColor = Color.Transparent;
        this.label1.TabIndex = 19;
        //
        // status
        //
        this.status.Name = "status";
        this.status.Location = new Point(19, 38);
        this.status.Size = new Size(620, 21);
        this.status.Text = "Loading data";
        this.status.ForeColor = Color.FromArgb(99, 116, 139);
        this.status.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.status.TextAlign = ContentAlignment.MiddleLeft;
        this.status.AutoEllipsis = true;
        this.status.BackColor = Color.Transparent;
        this.status.TabIndex = 20;
        //
        // upload
        //
        this.upload.Name = "upload";
        this.upload.Location = new Point(821, 16);
        this.upload.Size = new Size(150, 42);
        this.upload.Text = "Upload CSV";
        this.upload.BackColor = Color.FromArgb(57, 118, 168);
        this.upload.ForeColor = Color.White;
        this.upload.FlatStyle = FlatStyle.Flat;
        this.upload.Cursor = Cursors.Hand;
        this.upload.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.upload.UseVisualStyleBackColor = false;
        this.upload.TabStop = true;
        this.upload.FlatAppearance.BorderSize = 0;
        this.upload.TabIndex = 21;
        //
        // panel2
        //
        this.panel2.Name = "panel2";
        this.panel2.Location = new Point(26, 218);
        this.panel2.Size = new Size(237, 107);
        this.panel2.BackColor = Color.White;
        this.panel2.TabIndex = 22;
        //
        // label3
        //
        this.label3.Name = "label3";
        this.label3.Location = new Point(16, 9);
        this.label3.Size = new Size(207, 28);
        this.label3.Text = "TOTAL SALES VOLUME";
        this.label3.ForeColor = Color.FromArgb(99, 116, 139);
        this.label3.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label3.TextAlign = ContentAlignment.MiddleLeft;
        this.label3.AutoEllipsis = true;
        this.label3.BackColor = Color.Transparent;
        this.label3.TabIndex = 23;
        //
        // sales
        //
        this.sales.Name = "sales";
        this.sales.Location = new Point(16, 43);
        this.sales.Size = new Size(209, 48);
        this.sales.Text = "";
        this.sales.ForeColor = Color.FromArgb(7, 22, 41);
        this.sales.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.sales.TextAlign = ContentAlignment.MiddleLeft;
        this.sales.AutoEllipsis = true;
        this.sales.BackColor = Color.Transparent;
        this.sales.TabIndex = 24;
        //
        // panel4
        //
        this.panel4.Name = "panel4";
        this.panel4.Location = new Point(277, 218);
        this.panel4.Size = new Size(237, 107);
        this.panel4.BackColor = Color.White;
        this.panel4.TabIndex = 25;
        //
        // label5
        //
        this.label5.Name = "label5";
        this.label5.Location = new Point(16, 9);
        this.label5.Size = new Size(207, 28);
        this.label5.Text = "AVERAGE CUSTOMER RATING";
        this.label5.ForeColor = Color.FromArgb(99, 116, 139);
        this.label5.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label5.TextAlign = ContentAlignment.MiddleLeft;
        this.label5.AutoEllipsis = true;
        this.label5.BackColor = Color.Transparent;
        this.label5.TabIndex = 26;
        //
        // rating
        //
        this.rating.Name = "rating";
        this.rating.Location = new Point(16, 43);
        this.rating.Size = new Size(209, 48);
        this.rating.Text = "";
        this.rating.ForeColor = Color.FromArgb(7, 22, 41);
        this.rating.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.rating.TextAlign = ContentAlignment.MiddleLeft;
        this.rating.AutoEllipsis = true;
        this.rating.BackColor = Color.Transparent;
        this.rating.TabIndex = 27;
        //
        // panel6
        //
        this.panel6.Name = "panel6";
        this.panel6.Location = new Point(528, 218);
        this.panel6.Size = new Size(237, 107);
        this.panel6.BackColor = Color.White;
        this.panel6.TabIndex = 28;
        //
        // label7
        //
        this.label7.Name = "label7";
        this.label7.Location = new Point(16, 9);
        this.label7.Size = new Size(207, 28);
        this.label7.Text = "DRONE RECORDS";
        this.label7.ForeColor = Color.FromArgb(99, 116, 139);
        this.label7.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label7.TextAlign = ContentAlignment.MiddleLeft;
        this.label7.AutoEllipsis = true;
        this.label7.BackColor = Color.Transparent;
        this.label7.TabIndex = 29;
        //
        // records
        //
        this.records.Name = "records";
        this.records.Location = new Point(16, 43);
        this.records.Size = new Size(209, 48);
        this.records.Text = "";
        this.records.ForeColor = Color.FromArgb(7, 22, 41);
        this.records.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.records.TextAlign = ContentAlignment.MiddleLeft;
        this.records.AutoEllipsis = true;
        this.records.BackColor = Color.Transparent;
        this.records.TabIndex = 30;
        //
        // panel8
        //
        this.panel8.Name = "panel8";
        this.panel8.Location = new Point(779, 218);
        this.panel8.Size = new Size(237, 107);
        this.panel8.BackColor = Color.White;
        this.panel8.TabIndex = 31;
        //
        // label9
        //
        this.label9.Name = "label9";
        this.label9.Location = new Point(16, 9);
        this.label9.Size = new Size(207, 28);
        this.label9.Text = "DRONE MODELS";
        this.label9.ForeColor = Color.FromArgb(99, 116, 139);
        this.label9.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label9.TextAlign = ContentAlignment.MiddleLeft;
        this.label9.AutoEllipsis = true;
        this.label9.BackColor = Color.Transparent;
        this.label9.TabIndex = 32;
        //
        // models
        //
        this.models.Name = "models";
        this.models.Location = new Point(16, 43);
        this.models.Size = new Size(209, 48);
        this.models.Text = "";
        this.models.ForeColor = Color.FromArgb(7, 22, 41);
        this.models.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.models.TextAlign = ContentAlignment.MiddleLeft;
        this.models.AutoEllipsis = true;
        this.models.BackColor = Color.Transparent;
        this.models.TabIndex = 33;
        //
        // a
        //
        this.a.Name = "a";
        this.a.Location = new Point(26, 346);
        this.a.Size = new Size(484, 275);
        this.a.BackColor = Color.White;
        this.a.TabIndex = 34;
        //
        // label10
        //
        this.label10.Name = "label10";
        this.label10.Location = new Point(18, 10);
        this.label10.Size = new Size(448, 30);
        this.label10.Text = "Sales Volume by Model";
        this.label10.ForeColor = Color.FromArgb(7, 22, 41);
        this.label10.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label10.TextAlign = ContentAlignment.MiddleLeft;
        this.label10.AutoEllipsis = true;
        this.label10.BackColor = Color.Transparent;
        this.label10.TabIndex = 35;
        //
        // modelChart
        //
        this.modelChart.Name = "modelChart";
        this.modelChart.Location = new Point(12, 46);
        this.modelChart.Size = new Size(459, 209);
        this.modelChart.TabIndex = 36;
        //
        // b
        //
        this.b.Name = "b";
        this.b.Location = new Point(527, 346);
        this.b.Size = new Size(489, 275);
        this.b.BackColor = Color.White;
        this.b.TabIndex = 37;
        //
        // label11
        //
        this.label11.Name = "label11";
        this.label11.Location = new Point(18, 10);
        this.label11.Size = new Size(453, 30);
        this.label11.Text = "Historical Sales Trend";
        this.label11.ForeColor = Color.FromArgb(7, 22, 41);
        this.label11.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label11.TextAlign = ContentAlignment.MiddleLeft;
        this.label11.AutoEllipsis = true;
        this.label11.BackColor = Color.Transparent;
        this.label11.TabIndex = 38;
        //
        // trendChart
        //
        this.trendChart.Name = "trendChart";
        this.trendChart.Location = new Point(12, 46);
        this.trendChart.Size = new Size(464, 209);
        this.trendChart.LineMode = true;
        this.trendChart.TabIndex = 39;
        //
        // c
        //
        this.c.Name = "c";
        this.c.Location = new Point(26, 639);
        this.c.Size = new Size(484, 235);
        this.c.BackColor = Color.White;
        this.c.TabIndex = 40;
        //
        // label12
        //
        this.label12.Name = "label12";
        this.label12.Location = new Point(18, 10);
        this.label12.Size = new Size(448, 30);
        this.label12.Text = "Sales by Region";
        this.label12.ForeColor = Color.FromArgb(7, 22, 41);
        this.label12.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label12.TextAlign = ContentAlignment.MiddleLeft;
        this.label12.AutoEllipsis = true;
        this.label12.BackColor = Color.Transparent;
        this.label12.TabIndex = 41;
        //
        // regionChart
        //
        this.regionChart.Name = "regionChart";
        this.regionChart.Location = new Point(12, 43);
        this.regionChart.Size = new Size(459, 170);
        this.regionChart.TabIndex = 42;
        //
        // d
        //
        this.d.Name = "d";
        this.d.Location = new Point(527, 639);
        this.d.Size = new Size(489, 235);
        this.d.BackColor = Color.White;
        this.d.TabIndex = 43;
        //
        // label13
        //
        this.label13.Name = "label13";
        this.label13.Location = new Point(18, 10);
        this.label13.Size = new Size(453, 30);
        this.label13.Text = "Quick Actions";
        this.label13.ForeColor = Color.FromArgb(7, 22, 41);
        this.label13.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label13.TextAlign = ContentAlignment.MiddleLeft;
        this.label13.AutoEllipsis = true;
        this.label13.BackColor = Color.Transparent;
        this.label13.TabIndex = 44;
        //
        // salesButton
        //
        this.salesButton.Name = "salesButton";
        this.salesButton.Location = new Point(24, 58);
        this.salesButton.Size = new Size(209, 38);
        this.salesButton.Text = "Sales Prediction";
        this.salesButton.BackColor = Color.FromArgb(57, 118, 168);
        this.salesButton.ForeColor = Color.White;
        this.salesButton.FlatStyle = FlatStyle.Flat;
        this.salesButton.Cursor = Cursors.Hand;
        this.salesButton.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.salesButton.UseVisualStyleBackColor = false;
        this.salesButton.TabStop = true;
        this.salesButton.FlatAppearance.BorderSize = 0;
        this.salesButton.TabIndex = 45;
        //
        // maintenanceButton
        //
        this.maintenanceButton.Name = "maintenanceButton";
        this.maintenanceButton.Location = new Point(251, 58);
        this.maintenanceButton.Size = new Size(209, 38);
        this.maintenanceButton.Text = "Maintenance";
        this.maintenanceButton.BackColor = Color.FromArgb(57, 118, 168);
        this.maintenanceButton.ForeColor = Color.White;
        this.maintenanceButton.FlatStyle = FlatStyle.Flat;
        this.maintenanceButton.Cursor = Cursors.Hand;
        this.maintenanceButton.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.maintenanceButton.UseVisualStyleBackColor = false;
        this.maintenanceButton.TabStop = true;
        this.maintenanceButton.FlatAppearance.BorderSize = 0;
        this.maintenanceButton.TabIndex = 46;
        //
        // customerButton
        //
        this.customerButton.Name = "customerButton";
        this.customerButton.Location = new Point(24, 114);
        this.customerButton.Size = new Size(209, 38);
        this.customerButton.Text = "Customer Insights";
        this.customerButton.BackColor = Color.FromArgb(18, 59, 104);
        this.customerButton.ForeColor = Color.White;
        this.customerButton.FlatStyle = FlatStyle.Flat;
        this.customerButton.Cursor = Cursors.Hand;
        this.customerButton.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.customerButton.UseVisualStyleBackColor = false;
        this.customerButton.TabStop = true;
        this.customerButton.FlatAppearance.BorderSize = 0;
        this.customerButton.TabIndex = 47;
        //
        // reportsButton
        //
        this.reportsButton.Name = "reportsButton";
        this.reportsButton.Location = new Point(251, 114);
        this.reportsButton.Size = new Size(209, 38);
        this.reportsButton.Text = "Reports";
        this.reportsButton.BackColor = Color.FromArgb(18, 59, 104);
        this.reportsButton.ForeColor = Color.White;
        this.reportsButton.FlatStyle = FlatStyle.Flat;
        this.reportsButton.Cursor = Cursors.Hand;
        this.reportsButton.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.reportsButton.UseVisualStyleBackColor = false;
        this.reportsButton.TabStop = true;
        this.reportsButton.FlatAppearance.BorderSize = 0;
        this.reportsButton.TabIndex = 48;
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
        this.content.Controls.Add(this.banner);
        this.content.Controls.Add(this.panel2);
        this.content.Controls.Add(this.panel4);
        this.content.Controls.Add(this.panel6);
        this.content.Controls.Add(this.panel8);
        this.content.Controls.Add(this.a);
        this.content.Controls.Add(this.b);
        this.content.Controls.Add(this.c);
        this.content.Controls.Add(this.d);
        this.banner.Controls.Add(this.label1);
        this.banner.Controls.Add(this.status);
        this.banner.Controls.Add(this.upload);
        this.panel2.Controls.Add(this.label3);
        this.panel2.Controls.Add(this.sales);
        this.panel4.Controls.Add(this.label5);
        this.panel4.Controls.Add(this.rating);
        this.panel6.Controls.Add(this.label7);
        this.panel6.Controls.Add(this.records);
        this.panel8.Controls.Add(this.label9);
        this.panel8.Controls.Add(this.models);
        this.a.Controls.Add(this.label10);
        this.a.Controls.Add(this.modelChart);
        this.b.Controls.Add(this.label11);
        this.b.Controls.Add(this.trendChart);
        this.c.Controls.Add(this.label12);
        this.c.Controls.Add(this.regionChart);
        this.d.Controls.Add(this.label13);
        this.d.Controls.Add(this.salesButton);
        this.d.Controls.Add(this.maintenanceButton);
        this.d.Controls.Add(this.customerButton);
        this.d.Controls.Add(this.reportsButton);
        //
        // DashboardForm
        //
        this.Name = "DashboardForm";
        this.Text = "AERION | Dashboard";
        this.ClientSize = new Size(1280, 790);
        this.MinimumSize = new Size(1120, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 247, 251);
        this.Font = new Font("Manrope", 10F);
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        ((System.ComponentModel.ISupportInitialize)this.logo).EndInit();
        this.d.ResumeLayout(false);
        this.d.PerformLayout();
        this.c.ResumeLayout(false);
        this.c.PerformLayout();
        this.b.ResumeLayout(false);
        this.b.PerformLayout();
        this.a.ResumeLayout(false);
        this.a.PerformLayout();
        this.panel8.ResumeLayout(false);
        this.panel8.PerformLayout();
        this.panel6.ResumeLayout(false);
        this.panel6.PerformLayout();
        this.panel4.ResumeLayout(false);
        this.panel4.PerformLayout();
        this.panel2.ResumeLayout(false);
        this.panel2.PerformLayout();
        this.banner.ResumeLayout(false);
        this.banner.PerformLayout();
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
    private Panel banner;
    private Label label1;
    private Label status;
    private Button upload;
    private Panel panel2;
    private Label label3;
    private Label sales;
    private Panel panel4;
    private Label label5;
    private Label rating;
    private Panel panel6;
    private Label label7;
    private Label records;
    private Panel panel8;
    private Label label9;
    private Label models;
    private Panel a;
    private Label label10;
    private GraphPanel modelChart;
    private Panel b;
    private Label label11;
    private GraphPanel trendChart;
    private Panel c;
    private Label label12;
    private GraphPanel regionChart;
    private Panel d;
    private Label label13;
    private Button salesButton;
    private Button maintenanceButton;
    private Button customerButton;
    private Button reportsButton;
}
