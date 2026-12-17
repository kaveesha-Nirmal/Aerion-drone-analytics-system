#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class MaintenanceForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaintenanceForm));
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
        this.card = new Panel();
        this.label1 = new Label();
        this.label2 = new Label();
        this.model = new ComboBox();
        this.label3 = new Label();
        this.hours = new NumericUpDown();
        this.label4 = new Label();
        this.cycles = new NumericUpDown();
        this.label5 = new Label();
        this.temperature = new NumericUpDown();
        this.label6 = new Label();
        this.count = new NumericUpDown();
        this.label7 = new Label();
        this.lastDate = new DateTimePicker();
        this.check = new Button();
        this.reset = new Button();
        this.riskCard = new Panel();
        this.label8 = new Label();
        this.attention = new Label();
        this.score = new Label();
        this.reasons = new Label();
        this.advice = new Panel();
        this.label9 = new Label();
        this.recommendation = new Label();
        this.history = new Panel();
        this.label10 = new Label();
        this.classification = new Label();
        this.evaluation = new Label();
        this.chartCard = new Panel();
        this.label11 = new Label();
        this.chart = new GraphPanel();
        this.content.SuspendLayout();
        this.sidebar.SuspendLayout();
        this.sidebarTopRule.SuspendLayout();
        this.sidebarBottomRule.SuspendLayout();
        this.headerRule.SuspendLayout();
        this.card.SuspendLayout();
        this.riskCard.SuspendLayout();
        this.advice.SuspendLayout();
        this.history.SuspendLayout();
        this.chartCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.logo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.hours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.cycles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.temperature).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.count).BeginInit();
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
        this.navMaintenance.BackColor = Color.FromArgb(57, 118, 168);
        this.navMaintenance.ForeColor = Color.White;
        this.navMaintenance.FlatStyle = FlatStyle.Flat;
        this.navMaintenance.Cursor = Cursors.Hand;
        this.navMaintenance.Font = new Font("Manrope", 10F, FontStyle.Bold);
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
        this.pageTitle.Text = "Maintenance Analysis";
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
        this.pageSubtitle.Text = "Assess drone operational indicators and maintenance history";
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
        // card
        //
        this.card.Name = "card";
        this.card.Location = new Point(26, 132);
        this.card.Size = new Size(446, 565);
        this.card.BackColor = Color.White;
        this.card.TabIndex = 18;
        //
        // label1
        //
        this.label1.Name = "label1";
        this.label1.Location = new Point(18, 10);
        this.label1.Size = new Size(410, 30);
        this.label1.Text = "Drone Operational Inputs";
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
        this.label2.Location = new Point(20, 55);
        this.label2.Size = new Size(190, 22);
        this.label2.Text = "Drone Model";
        this.label2.ForeColor = Color.FromArgb(99, 116, 139);
        this.label2.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label2.TextAlign = ContentAlignment.MiddleLeft;
        this.label2.AutoEllipsis = true;
        this.label2.BackColor = Color.Transparent;
        this.label2.TabIndex = 20;
        //
        // model
        //
        this.model.Name = "model";
        this.model.Location = new Point(20, 82);
        this.model.Size = new Size(397, 28);
        this.model.DropDownStyle = ComboBoxStyle.DropDownList;
        this.model.Font = new Font("Manrope", 10F);
        this.model.BackColor = Color.White;
        this.model.ForeColor = Color.FromArgb(17, 24, 39);
        this.model.Items.AddRange(new object[] { "PD-100", "PD-200", "PD-300" });
        this.model.SelectedIndex = 0;
        this.model.TabIndex = 21;
        //
        // label3
        //
        this.label3.Name = "label3";
        this.label3.Location = new Point(20, 131);
        this.label3.Size = new Size(188, 22);
        this.label3.Text = "Flight Hours";
        this.label3.ForeColor = Color.FromArgb(99, 116, 139);
        this.label3.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label3.TextAlign = ContentAlignment.MiddleLeft;
        this.label3.AutoEllipsis = true;
        this.label3.BackColor = Color.Transparent;
        this.label3.TabIndex = 22;
        //
        // hours
        //
        this.hours.Name = "hours";
        this.hours.Location = new Point(20, 157);
        this.hours.Size = new Size(187, 28);
        this.hours.Maximum = 100000M;
        this.hours.Minimum = 0M;
        this.hours.DecimalPlaces = 0;
        this.hours.Increment = 1M;
        this.hours.Value = 180M;
        this.hours.Font = new Font("Manrope", 10F);
        this.hours.BackColor = Color.White;
        this.hours.ForeColor = Color.FromArgb(17, 24, 39);
        this.hours.TabIndex = 23;
        //
        // label4
        //
        this.label4.Name = "label4";
        this.label4.Location = new Point(226, 131);
        this.label4.Size = new Size(184, 22);
        this.label4.Text = "Battery Cycles";
        this.label4.ForeColor = Color.FromArgb(99, 116, 139);
        this.label4.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label4.TextAlign = ContentAlignment.MiddleLeft;
        this.label4.AutoEllipsis = true;
        this.label4.BackColor = Color.Transparent;
        this.label4.TabIndex = 24;
        //
        // cycles
        //
        this.cycles.Name = "cycles";
        this.cycles.Location = new Point(227, 157);
        this.cycles.Size = new Size(186, 28);
        this.cycles.Maximum = 100000M;
        this.cycles.Minimum = 0M;
        this.cycles.DecimalPlaces = 0;
        this.cycles.Increment = 1M;
        this.cycles.Value = 70M;
        this.cycles.Font = new Font("Manrope", 10F);
        this.cycles.BackColor = Color.White;
        this.cycles.ForeColor = Color.FromArgb(17, 24, 39);
        this.cycles.TabIndex = 25;
        //
        // label5
        //
        this.label5.Name = "label5";
        this.label5.Location = new Point(20, 216);
        this.label5.Size = new Size(193, 22);
        this.label5.Text = "Max Engine Temperature";
        this.label5.ForeColor = Color.FromArgb(99, 116, 139);
        this.label5.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label5.TextAlign = ContentAlignment.MiddleLeft;
        this.label5.AutoEllipsis = true;
        this.label5.BackColor = Color.Transparent;
        this.label5.TabIndex = 26;
        //
        // temperature
        //
        this.temperature.Name = "temperature";
        this.temperature.Location = new Point(20, 243);
        this.temperature.Size = new Size(187, 28);
        this.temperature.Maximum = 300M;
        this.temperature.Minimum = 0M;
        this.temperature.DecimalPlaces = 0;
        this.temperature.Increment = 1M;
        this.temperature.Value = 88M;
        this.temperature.Font = new Font("Manrope", 10F);
        this.temperature.BackColor = Color.White;
        this.temperature.ForeColor = Color.FromArgb(17, 24, 39);
        this.temperature.TabIndex = 27;
        //
        // label6
        //
        this.label6.Name = "label6";
        this.label6.Location = new Point(226, 216);
        this.label6.Size = new Size(188, 22);
        this.label6.Text = "Maintenance Count";
        this.label6.ForeColor = Color.FromArgb(99, 116, 139);
        this.label6.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label6.TextAlign = ContentAlignment.MiddleLeft;
        this.label6.AutoEllipsis = true;
        this.label6.BackColor = Color.Transparent;
        this.label6.TabIndex = 28;
        //
        // count
        //
        this.count.Name = "count";
        this.count.Location = new Point(227, 243);
        this.count.Size = new Size(186, 28);
        this.count.Maximum = 100M;
        this.count.Minimum = 0M;
        this.count.DecimalPlaces = 0;
        this.count.Increment = 1M;
        this.count.Value = 2M;
        this.count.Font = new Font("Manrope", 10F);
        this.count.BackColor = Color.White;
        this.count.ForeColor = Color.FromArgb(17, 24, 39);
        this.count.TabIndex = 29;
        //
        // label7
        //
        this.label7.Name = "label7";
        this.label7.Location = new Point(20, 302);
        this.label7.Size = new Size(384, 22);
        this.label7.Text = "Last Maintenance Date";
        this.label7.ForeColor = Color.FromArgb(99, 116, 139);
        this.label7.Font = new Font("Manrope", 9F, FontStyle.Bold);
        this.label7.TextAlign = ContentAlignment.MiddleLeft;
        this.label7.AutoEllipsis = true;
        this.label7.BackColor = Color.Transparent;
        this.label7.TabIndex = 30;
        //
        // lastDate
        //
        this.lastDate.Name = "lastDate";
        this.lastDate.Location = new Point(20, 329);
        this.lastDate.Size = new Size(395, 29);
        this.lastDate.Format = DateTimePickerFormat.Custom;
        this.lastDate.CustomFormat = "MM/dd/yyyy";
        this.lastDate.Font = new Font("Manrope", 10);
        this.lastDate.Value = new DateTime(2023, 10, 20);
        this.lastDate.TabIndex = 31;
        //
        // check
        //
        this.check.Name = "check";
        this.check.Location = new Point(20, 398);
        this.check.Size = new Size(397, 45);
        this.check.Text = "Check Maintenance";
        this.check.BackColor = Color.FromArgb(57, 118, 168);
        this.check.ForeColor = Color.White;
        this.check.FlatStyle = FlatStyle.Flat;
        this.check.Cursor = Cursors.Hand;
        this.check.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.check.UseVisualStyleBackColor = false;
        this.check.TabStop = true;
        this.check.FlatAppearance.BorderSize = 0;
        this.check.TabIndex = 32;
        //
        // reset
        //
        this.reset.Name = "reset";
        this.reset.Location = new Point(20, 461);
        this.reset.Size = new Size(397, 39);
        this.reset.Text = "Reset Inputs";
        this.reset.BackColor = Color.FromArgb(18, 59, 104);
        this.reset.ForeColor = Color.White;
        this.reset.FlatStyle = FlatStyle.Flat;
        this.reset.Cursor = Cursors.Hand;
        this.reset.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        this.reset.UseVisualStyleBackColor = false;
        this.reset.TabStop = true;
        this.reset.FlatAppearance.BorderSize = 0;
        this.reset.TabIndex = 33;
        //
        // riskCard
        //
        this.riskCard.Name = "riskCard";
        this.riskCard.Location = new Point(490, 132);
        this.riskCard.Size = new Size(526, 202);
        this.riskCard.BackColor = Color.White;
        this.riskCard.TabIndex = 34;
        //
        // label8
        //
        this.label8.Name = "label8";
        this.label8.Location = new Point(18, 10);
        this.label8.Size = new Size(490, 30);
        this.label8.Text = "Operational Risk Screening";
        this.label8.ForeColor = Color.FromArgb(7, 22, 41);
        this.label8.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label8.TextAlign = ContentAlignment.MiddleLeft;
        this.label8.AutoEllipsis = true;
        this.label8.BackColor = Color.Transparent;
        this.label8.TabIndex = 35;
        //
        // attention
        //
        this.attention.Name = "attention";
        this.attention.Location = new Point(22, 51);
        this.attention.Size = new Size(478, 48);
        this.attention.Text = "Awaiting assessment";
        this.attention.ForeColor = Color.FromArgb(7, 22, 41);
        this.attention.Font = new Font("Manrope", 26F, FontStyle.Bold);
        this.attention.TextAlign = ContentAlignment.MiddleLeft;
        this.attention.AutoEllipsis = true;
        this.attention.BackColor = Color.Transparent;
        this.attention.TabIndex = 36;
        //
        // score
        //
        this.score.Name = "score";
        this.score.Location = new Point(22, 105);
        this.score.Size = new Size(475, 32);
        this.score.Text = "Risk Score: -";
        this.score.ForeColor = Color.FromArgb(18, 59, 104);
        this.score.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.score.TextAlign = ContentAlignment.MiddleLeft;
        this.score.AutoEllipsis = true;
        this.score.BackColor = Color.Transparent;
        this.score.TabIndex = 37;
        //
        // reasons
        //
        this.reasons.Name = "reasons";
        this.reasons.Location = new Point(22, 142);
        this.reasons.Size = new Size(479, 44);
        this.reasons.Text = "";
        this.reasons.ForeColor = Color.FromArgb(99, 116, 139);
        this.reasons.Font = new Font("DM Sans", 10F, FontStyle.Regular);
        this.reasons.TextAlign = ContentAlignment.MiddleLeft;
        this.reasons.AutoEllipsis = true;
        this.reasons.BackColor = Color.Transparent;
        this.reasons.TabIndex = 38;
        //
        // advice
        //
        this.advice.Name = "advice";
        this.advice.Location = new Point(490, 350);
        this.advice.Size = new Size(526, 151);
        this.advice.BackColor = Color.White;
        this.advice.TabIndex = 39;
        //
        // label9
        //
        this.label9.Name = "label9";
        this.label9.Location = new Point(18, 10);
        this.label9.Size = new Size(490, 30);
        this.label9.Text = "Recommended Action";
        this.label9.ForeColor = Color.FromArgb(7, 22, 41);
        this.label9.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label9.TextAlign = ContentAlignment.MiddleLeft;
        this.label9.AutoEllipsis = true;
        this.label9.BackColor = Color.Transparent;
        this.label9.TabIndex = 40;
        //
        // recommendation
        //
        this.recommendation.Name = "recommendation";
        this.recommendation.Location = new Point(22, 53);
        this.recommendation.Size = new Size(476, 62);
        this.recommendation.Text = "";
        this.recommendation.ForeColor = Color.FromArgb(18, 59, 104);
        this.recommendation.Font = new Font("DM Sans", 12F, FontStyle.Regular);
        this.recommendation.TextAlign = ContentAlignment.MiddleLeft;
        this.recommendation.AutoEllipsis = true;
        this.recommendation.BackColor = Color.Transparent;
        this.recommendation.TabIndex = 41;
        //
        // history
        //
        this.history.Name = "history";
        this.history.Location = new Point(490, 516);
        this.history.Size = new Size(526, 181);
        this.history.BackColor = Color.White;
        this.history.TabIndex = 42;
        //
        // label10
        //
        this.label10.Name = "label10";
        this.label10.Location = new Point(18, 10);
        this.label10.Size = new Size(490, 30);
        this.label10.Text = "Machine Learning Classification";
        this.label10.ForeColor = Color.FromArgb(7, 22, 41);
        this.label10.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label10.TextAlign = ContentAlignment.MiddleLeft;
        this.label10.AutoEllipsis = true;
        this.label10.BackColor = Color.Transparent;
        this.label10.TabIndex = 43;
        //
        // classification
        //
        this.classification.Name = "classification";
        this.classification.Location = new Point(22, 54);
        this.classification.Size = new Size(475, 44);
        this.classification.Text = "Awaiting prediction";
        this.classification.ForeColor = Color.FromArgb(7, 22, 41);
        this.classification.Font = new Font("Manrope", 13F, FontStyle.Bold);
        this.classification.TextAlign = ContentAlignment.MiddleLeft;
        this.classification.AutoEllipsis = true;
        this.classification.BackColor = Color.Transparent;
        this.classification.TabIndex = 44;
        //
        // evaluation
        //
        this.evaluation.Name = "evaluation";
        this.evaluation.Location = new Point(22, 107);
        this.evaluation.Size = new Size(474, 43);
        this.evaluation.Text = "Historical maintenance frequency classification";
        this.evaluation.ForeColor = Color.FromArgb(99, 116, 139);
        this.evaluation.Font = new Font("DM Sans", 10F, FontStyle.Regular);
        this.evaluation.TextAlign = ContentAlignment.MiddleLeft;
        this.evaluation.AutoEllipsis = true;
        this.evaluation.BackColor = Color.Transparent;
        this.evaluation.TabIndex = 45;
        //
        // chartCard
        //
        this.chartCard.Name = "chartCard";
        this.chartCard.Location = new Point(26, 717);
        this.chartCard.Size = new Size(990, 231);
        this.chartCard.BackColor = Color.White;
        this.chartCard.TabIndex = 46;
        //
        // label11
        //
        this.label11.Name = "label11";
        this.label11.Location = new Point(18, 10);
        this.label11.Size = new Size(954, 30);
        this.label11.Text = "Maintenance Attention Distribution";
        this.label11.ForeColor = Color.FromArgb(7, 22, 41);
        this.label11.Font = new Font("Manrope", 11F, FontStyle.Bold);
        this.label11.TextAlign = ContentAlignment.MiddleLeft;
        this.label11.AutoEllipsis = true;
        this.label11.BackColor = Color.Transparent;
        this.label11.TabIndex = 47;
        //
        // chart
        //
        this.chart.Name = "chart";
        this.chart.Location = new Point(14, 44);
        this.chart.Size = new Size(961, 170);
        this.chart.TabIndex = 48;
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
        this.content.Controls.Add(this.card);
        this.content.Controls.Add(this.riskCard);
        this.content.Controls.Add(this.advice);
        this.content.Controls.Add(this.history);
        this.content.Controls.Add(this.chartCard);
        this.card.Controls.Add(this.label1);
        this.card.Controls.Add(this.label2);
        this.card.Controls.Add(this.model);
        this.card.Controls.Add(this.label3);
        this.card.Controls.Add(this.hours);
        this.card.Controls.Add(this.label4);
        this.card.Controls.Add(this.cycles);
        this.card.Controls.Add(this.label5);
        this.card.Controls.Add(this.temperature);
        this.card.Controls.Add(this.label6);
        this.card.Controls.Add(this.count);
        this.card.Controls.Add(this.label7);
        this.card.Controls.Add(this.lastDate);
        this.card.Controls.Add(this.check);
        this.card.Controls.Add(this.reset);
        this.riskCard.Controls.Add(this.label8);
        this.riskCard.Controls.Add(this.attention);
        this.riskCard.Controls.Add(this.score);
        this.riskCard.Controls.Add(this.reasons);
        this.advice.Controls.Add(this.label9);
        this.advice.Controls.Add(this.recommendation);
        this.history.Controls.Add(this.label10);
        this.history.Controls.Add(this.classification);
        this.history.Controls.Add(this.evaluation);
        this.chartCard.Controls.Add(this.label11);
        this.chartCard.Controls.Add(this.chart);
        //
        // MaintenanceForm
        //
        this.Name = "MaintenanceForm";
        this.Text = "AERION | Maintenance Analysis";
        this.ClientSize = new Size(1280, 790);
        this.MinimumSize = new Size(1120, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 247, 251);
        this.Font = new Font("Manrope", 10F);
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        ((System.ComponentModel.ISupportInitialize)this.logo).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.hours).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.cycles).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.temperature).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.count).EndInit();
        this.chartCard.ResumeLayout(false);
        this.chartCard.PerformLayout();
        this.history.ResumeLayout(false);
        this.history.PerformLayout();
        this.advice.ResumeLayout(false);
        this.advice.PerformLayout();
        this.riskCard.ResumeLayout(false);
        this.riskCard.PerformLayout();
        this.card.ResumeLayout(false);
        this.card.PerformLayout();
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
    private Panel card;
    private Label label1;
    private Label label2;
    private ComboBox model;
    private Label label3;
    private NumericUpDown hours;
    private Label label4;
    private NumericUpDown cycles;
    private Label label5;
    private NumericUpDown temperature;
    private Label label6;
    private NumericUpDown count;
    private Label label7;
    private DateTimePicker lastDate;
    private Button check;
    private Button reset;
    private Panel riskCard;
    private Label label8;
    private Label attention;
    private Label score;
    private Label reasons;
    private Panel advice;
    private Label label9;
    private Label recommendation;
    private Panel history;
    private Label label10;
    private Label classification;
    private Label evaluation;
    private Panel chartCard;
    private Label label11;
    private GraphPanel chart;
}
