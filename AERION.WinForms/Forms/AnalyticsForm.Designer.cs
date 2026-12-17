#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class AnalyticsForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalyticsForm));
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
        this.filter = new Panel();
        this.label1 = new Label();
        this.model = new ComboBox();
        this.label2 = new Label();
        this.region = new ComboBox();
        this.apply = new Button();
        this.reset = new Button();
        this.label3 = new Label();
        this.chartType = new ComboBox();
        this.panel4 = new Panel();
        this.label5 = new Label();
        this.count = new Label();
        this.panel6 = new Panel();
        this.label7 = new Label();
        this.average = new Label();
        this.panel8 = new Panel();
        this.label9 = new Label();
        this.duplicates = new Label();
        this.panel10 = new Panel();
        this.label11 = new Label();
        this.missing = new Label();
        this.chartCard = new Panel();
        this.label12 = new Label();
        this.chart = new GraphPanel();
        this.tableCard = new Panel();
        this.label13 = new Label();
        this.grid = new DataGridView();
        DataGridViewCellStyle gridColumnHeadersDefaultCellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle gridDefaultCellStyle = new DataGridViewCellStyle();
        this.content.SuspendLayout();
        this.sidebar.SuspendLayout();
        this.sidebarTopRule.SuspendLayout();
        this.sidebarBottomRule.SuspendLayout();
        this.headerRule.SuspendLayout();
        this.filter.SuspendLayout();
        this.panel4.SuspendLayout();
        this.panel6.SuspendLayout();
        this.panel8.SuspendLayout();
        this.panel10.SuspendLayout();
        this.chartCard.SuspendLayout();
        this.tableCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.logo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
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
        this.navAnalytics.BackColor = Color.FromArgb(57, 118, 168);
        this.navAnalytics.ForeColor = Color.White;
        this.navAnalytics.FlatStyle = FlatStyle.Flat;
        this.navAnalytics.Cursor = Cursors.Hand;
        this.navAnalytics.Font = new Font("Manrope", 10F, FontStyle.Bold);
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
        this.pageTitle.Text = "Data Analytics";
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
        this.pageSubtitle.Text = "Explore and analyse the drone sales dataset";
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
        // filter
        //
        this.filter.Name = "filter";
        this.filter.Location = new Point(26, 126);
        this.filter.Size = new Size(990, 110);
        this.filter.BackColor = Color.White;
        this.filter.TabIndex = 18;
        //
        // label1
        //
        this.label1.Name = "label1";
        this.label1.Location = new Point(17, 12);
        this.label1.Size = new Size(179, 25);
        this.label1.Text = "Drone Model";
        this.label1.ForeColor = Color.FromArgb(99, 116, 139);
        this.label1.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label1.TextAlign = ContentAlignment.MiddleLeft;
        this.label1.AutoEllipsis = true;
        this.label1.BackColor = Color.Transparent;
        this.label1.TabIndex = 19;
        //
        // model
        //
        this.model.Name = "model";
        this.model.Location = new Point(18, 41);
        this.model.Size = new Size(186, 28);
        this.model.DropDownStyle = ComboBoxStyle.DropDownList;
        this.model.Font = new Font("Manrope", 10F);
        this.model.BackColor = Color.White;
        this.model.ForeColor = Color.FromArgb(17, 24, 39);
        this.model.Items.AddRange(new object[] { "All Models", "PD-100", "PD-200", "PD-300" });
        this.model.SelectedIndex = 0;
        this.model.TabIndex = 20;
        //
        // label2
        //
        this.label2.Name = "label2";
        this.label2.Location = new Point(222, 12);
        this.label2.Size = new Size(179, 25);
        this.label2.Text = "Sales Region";
        this.label2.ForeColor = Color.FromArgb(99, 116, 139);
        this.label2.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label2.TextAlign = ContentAlignment.MiddleLeft;
        this.label2.AutoEllipsis = true;
        this.label2.BackColor = Color.Transparent;
        this.label2.TabIndex = 21;
        //
        // region
        //
        this.region.Name = "region";
        this.region.Location = new Point(223, 41);
        this.region.Size = new Size(205, 28);
        this.region.DropDownStyle = ComboBoxStyle.DropDownList;
        this.region.Font = new Font("Manrope", 10F);
        this.region.BackColor = Color.White;
        this.region.ForeColor = Color.FromArgb(17, 24, 39);
        this.region.Items.AddRange(new object[] { "All Regions", "North America", "Europe", "Asia" });
        this.region.SelectedIndex = 0;
        this.region.TabIndex = 22;
        //
        // apply
        //
        this.apply.Name = "apply";
        this.apply.Location = new Point(452, 36);
        this.apply.Size = new Size(140, 38);
        this.apply.Text = "Apply Filter";
        this.apply.BackColor = Color.FromArgb(57, 118, 168);
        this.apply.ForeColor = Color.White;
        this.apply.FlatStyle = FlatStyle.Flat;
        this.apply.Cursor = Cursors.Hand;
        this.apply.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.apply.UseVisualStyleBackColor = false;
        this.apply.TabStop = true;
        this.apply.FlatAppearance.BorderSize = 0;
        this.apply.TabIndex = 23;
        //
        // reset
        //
        this.reset.Name = "reset";
        this.reset.Location = new Point(606, 36);
        this.reset.Size = new Size(115, 38);
        this.reset.Text = "Reset";
        this.reset.BackColor = Color.FromArgb(18, 59, 104);
        this.reset.ForeColor = Color.White;
        this.reset.FlatStyle = FlatStyle.Flat;
        this.reset.Cursor = Cursors.Hand;
        this.reset.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.reset.UseVisualStyleBackColor = false;
        this.reset.TabStop = true;
        this.reset.FlatAppearance.BorderSize = 0;
        this.reset.TabIndex = 24;
        //
        // label3
        //
        this.label3.Name = "label3";
        this.label3.Location = new Point(740, 12);
        this.label3.Size = new Size(200, 25);
        this.label3.Text = "Chart";
        this.label3.ForeColor = Color.FromArgb(99, 116, 139);
        this.label3.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label3.TextAlign = ContentAlignment.MiddleLeft;
        this.label3.AutoEllipsis = true;
        this.label3.BackColor = Color.Transparent;
        this.label3.TabIndex = 25;
        //
        // chartType
        //
        this.chartType.Name = "chartType";
        this.chartType.Location = new Point(739, 41);
        this.chartType.Size = new Size(226, 28);
        this.chartType.DropDownStyle = ComboBoxStyle.DropDownList;
        this.chartType.Font = new Font("Manrope", 10F);
        this.chartType.BackColor = Color.White;
        this.chartType.ForeColor = Color.FromArgb(17, 24, 39);
        this.chartType.Items.AddRange(new object[] { "Sales by Model", "Sales by Region", "Sales by Date", "Rating Segments", "Maintenance Levels", "Operational Flight Hours" });
        this.chartType.SelectedIndex = 0;
        this.chartType.TabIndex = 26;
        //
        // panel4
        //
        this.panel4.Name = "panel4";
        this.panel4.Location = new Point(26, 253);
        this.panel4.Size = new Size(237, 107);
        this.panel4.BackColor = Color.White;
        this.panel4.TabIndex = 27;
        //
        // label5
        //
        this.label5.Name = "label5";
        this.label5.Location = new Point(16, 9);
        this.label5.Size = new Size(207, 28);
        this.label5.Text = "DISPLAYED ROWS";
        this.label5.ForeColor = Color.FromArgb(99, 116, 139);
        this.label5.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label5.TextAlign = ContentAlignment.MiddleLeft;
        this.label5.AutoEllipsis = true;
        this.label5.BackColor = Color.Transparent;
        this.label5.TabIndex = 28;
        //
        // count
        //
        this.count.Name = "count";
        this.count.Location = new Point(16, 43);
        this.count.Size = new Size(209, 48);
        this.count.Text = "";
        this.count.ForeColor = Color.FromArgb(7, 22, 41);
        this.count.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.count.TextAlign = ContentAlignment.MiddleLeft;
        this.count.AutoEllipsis = true;
        this.count.BackColor = Color.Transparent;
        this.count.TabIndex = 29;
        //
        // panel6
        //
        this.panel6.Name = "panel6";
        this.panel6.Location = new Point(277, 253);
        this.panel6.Size = new Size(237, 107);
        this.panel6.BackColor = Color.White;
        this.panel6.TabIndex = 30;
        //
        // label7
        //
        this.label7.Name = "label7";
        this.label7.Location = new Point(16, 9);
        this.label7.Size = new Size(207, 28);
        this.label7.Text = "AVERAGE SALES VOLUME";
        this.label7.ForeColor = Color.FromArgb(99, 116, 139);
        this.label7.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label7.TextAlign = ContentAlignment.MiddleLeft;
        this.label7.AutoEllipsis = true;
        this.label7.BackColor = Color.Transparent;
        this.label7.TabIndex = 31;
        //
        // average
        //
        this.average.Name = "average";
        this.average.Location = new Point(16, 43);
        this.average.Size = new Size(209, 48);
        this.average.Text = "";
        this.average.ForeColor = Color.FromArgb(7, 22, 41);
        this.average.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.average.TextAlign = ContentAlignment.MiddleLeft;
        this.average.AutoEllipsis = true;
        this.average.BackColor = Color.Transparent;
        this.average.TabIndex = 32;
        //
        // panel8
        //
        this.panel8.Name = "panel8";
        this.panel8.Location = new Point(528, 253);
        this.panel8.Size = new Size(237, 107);
        this.panel8.BackColor = Color.White;
        this.panel8.TabIndex = 33;
        //
        // label9
        //
        this.label9.Name = "label9";
        this.label9.Location = new Point(16, 9);
        this.label9.Size = new Size(207, 28);
        this.label9.Text = "DUPLICATE IDs";
        this.label9.ForeColor = Color.FromArgb(99, 116, 139);
        this.label9.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label9.TextAlign = ContentAlignment.MiddleLeft;
        this.label9.AutoEllipsis = true;
        this.label9.BackColor = Color.Transparent;
        this.label9.TabIndex = 34;
        //
        // duplicates
        //
        this.duplicates.Name = "duplicates";
        this.duplicates.Location = new Point(16, 43);
        this.duplicates.Size = new Size(209, 48);
        this.duplicates.Text = "";
        this.duplicates.ForeColor = Color.FromArgb(7, 22, 41);
        this.duplicates.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.duplicates.TextAlign = ContentAlignment.MiddleLeft;
        this.duplicates.AutoEllipsis = true;
        this.duplicates.BackColor = Color.Transparent;
        this.duplicates.TabIndex = 35;
        //
        // panel10
        //
        this.panel10.Name = "panel10";
        this.panel10.Location = new Point(779, 253);
        this.panel10.Size = new Size(237, 107);
        this.panel10.BackColor = Color.White;
        this.panel10.TabIndex = 36;
        //
        // label11
        //
        this.label11.Name = "label11";
        this.label11.Location = new Point(16, 9);
        this.label11.Size = new Size(207, 28);
        this.label11.Text = "MISSING VALUES";
        this.label11.ForeColor = Color.FromArgb(99, 116, 139);
        this.label11.Font = new Font("DM Sans", 9F, FontStyle.Regular);
        this.label11.TextAlign = ContentAlignment.MiddleLeft;
        this.label11.AutoEllipsis = true;
        this.label11.BackColor = Color.Transparent;
        this.label11.TabIndex = 37;
        //
        // missing
        //
        this.missing.Name = "missing";
        this.missing.Location = new Point(16, 43);
        this.missing.Size = new Size(209, 48);
        this.missing.Text = "";
        this.missing.ForeColor = Color.FromArgb(7, 22, 41);
        this.missing.Font = new Font("Manrope", 21F, FontStyle.Bold);
        this.missing.TextAlign = ContentAlignment.MiddleLeft;
        this.missing.AutoEllipsis = true;
        this.missing.BackColor = Color.Transparent;
        this.missing.TabIndex = 38;
        //
        // chartCard
        //
        this.chartCard.Name = "chartCard";
        this.chartCard.Location = new Point(26, 378);
        this.chartCard.Size = new Size(990, 268);
        this.chartCard.BackColor = Color.White;
        this.chartCard.TabIndex = 39;
        //
        // label12
        //
        this.label12.Name = "label12";
        this.label12.Location = new Point(18, 10);
        this.label12.Size = new Size(954, 30);
        this.label12.Text = "Analytical Chart";
        this.label12.ForeColor = Color.FromArgb(7, 22, 41);
        this.label12.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label12.TextAlign = ContentAlignment.MiddleLeft;
        this.label12.AutoEllipsis = true;
        this.label12.BackColor = Color.Transparent;
        this.label12.TabIndex = 40;
        //
        // chart
        //
        this.chart.Name = "chart";
        this.chart.Location = new Point(17, 41);
        this.chart.Size = new Size(955, 213);
        this.chart.TabIndex = 41;
        //
        // tableCard
        //
        this.tableCard.Name = "tableCard";
        this.tableCard.Location = new Point(26, 662);
        this.tableCard.Size = new Size(990, 420);
        this.tableCard.BackColor = Color.White;
        this.tableCard.TabIndex = 42;
        //
        // label13
        //
        this.label13.Name = "label13";
        this.label13.Location = new Point(18, 10);
        this.label13.Size = new Size(954, 30);
        this.label13.Text = "Drone Dataset Preview";
        this.label13.ForeColor = Color.FromArgb(7, 22, 41);
        this.label13.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label13.TextAlign = ContentAlignment.MiddleLeft;
        this.label13.AutoEllipsis = true;
        this.label13.BackColor = Color.Transparent;
        this.label13.TabIndex = 43;
        //
        // grid
        //
        this.grid.Name = "grid";
        this.grid.Location = new Point(15, 46);
        this.grid.Size = new Size(960, 356);
        this.grid.ReadOnly = true;
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        this.grid.BackgroundColor = Color.White;
        this.grid.BorderStyle = BorderStyle.None;
        this.grid.GridColor = Color.FromArgb(229, 231, 235);
        this.grid.EnableHeadersVisualStyles = false;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 59, 104);
        gridColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridDefaultCellStyle.BackColor = Color.White;
        gridDefaultCellStyle.SelectionBackColor = Color.FromArgb(169, 213, 242);
        gridDefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 22, 41);
        this.grid.ColumnHeadersDefaultCellStyle = gridColumnHeadersDefaultCellStyle;
        this.grid.DefaultCellStyle = gridDefaultCellStyle;
        this.grid.TabIndex = 44;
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
        this.content.Controls.Add(this.filter);
        this.content.Controls.Add(this.panel4);
        this.content.Controls.Add(this.panel6);
        this.content.Controls.Add(this.panel8);
        this.content.Controls.Add(this.panel10);
        this.content.Controls.Add(this.chartCard);
        this.content.Controls.Add(this.tableCard);
        this.filter.Controls.Add(this.label1);
        this.filter.Controls.Add(this.model);
        this.filter.Controls.Add(this.label2);
        this.filter.Controls.Add(this.region);
        this.filter.Controls.Add(this.apply);
        this.filter.Controls.Add(this.reset);
        this.filter.Controls.Add(this.label3);
        this.filter.Controls.Add(this.chartType);
        this.panel4.Controls.Add(this.label5);
        this.panel4.Controls.Add(this.count);
        this.panel6.Controls.Add(this.label7);
        this.panel6.Controls.Add(this.average);
        this.panel8.Controls.Add(this.label9);
        this.panel8.Controls.Add(this.duplicates);
        this.panel10.Controls.Add(this.label11);
        this.panel10.Controls.Add(this.missing);
        this.chartCard.Controls.Add(this.label12);
        this.chartCard.Controls.Add(this.chart);
        this.tableCard.Controls.Add(this.label13);
        this.tableCard.Controls.Add(this.grid);
        //
        // AnalyticsForm
        //
        this.Name = "AnalyticsForm";
        this.Text = "AERION | Data Analytics";
        this.ClientSize = new Size(1280, 790);
        this.MinimumSize = new Size(1120, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 247, 251);
        this.Font = new Font("Manrope", 10F);
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        ((System.ComponentModel.ISupportInitialize)this.logo).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
        this.tableCard.ResumeLayout(false);
        this.tableCard.PerformLayout();
        this.chartCard.ResumeLayout(false);
        this.chartCard.PerformLayout();
        this.panel10.ResumeLayout(false);
        this.panel10.PerformLayout();
        this.panel8.ResumeLayout(false);
        this.panel8.PerformLayout();
        this.panel6.ResumeLayout(false);
        this.panel6.PerformLayout();
        this.panel4.ResumeLayout(false);
        this.panel4.PerformLayout();
        this.filter.ResumeLayout(false);
        this.filter.PerformLayout();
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
    private Panel filter;
    private Label label1;
    private ComboBox model;
    private Label label2;
    private ComboBox region;
    private Button apply;
    private Button reset;
    private Label label3;
    private ComboBox chartType;
    private Panel panel4;
    private Label label5;
    private Label count;
    private Panel panel6;
    private Label label7;
    private Label average;
    private Panel panel8;
    private Label label9;
    private Label duplicates;
    private Panel panel10;
    private Label label11;
    private Label missing;
    private Panel chartCard;
    private Label label12;
    private GraphPanel chart;
    private Panel tableCard;
    private Label label13;
    private DataGridView grid;
}
