#nullable disable
using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Controls;

namespace AERION.WinForms.Forms;

partial class SalesForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesForm));
        content = new Panel();
        pageTitle = new Label();
        pageSubtitle = new Label();
        companyLabel = new Label();
        headerRule = new Panel();
        inputs = new Panel();
        label1 = new Label();
        label2 = new Label();
        model = new ComboBox();
        label3 = new Label();
        rating = new NumericUpDown();
        label4 = new Label();
        maintenance = new NumericUpDown();
        label5 = new Label();
        hours = new NumericUpDown();
        label6 = new Label();
        cycles = new NumericUpDown();
        label7 = new Label();
        temperature = new NumericUpDown();
        predict = new Button();
        clear = new Button();
        result = new Panel();
        label8 = new Label();
        prediction = new Label();
        modelName = new Label();
        metric = new Label();
        metricsCard = new Panel();
        label9 = new Label();
        factors = new Label();
        note = new Panel();
        label10 = new Label();
        status = new Label();
        chartBox = new Panel();
        label11 = new Label();
        chart = new GraphPanel();
        sidebar = new Panel();
        logo = new PictureBox();
        brandTitle = new Label();
        brandSubtitle = new Label();
        sidebarTopRule = new Panel();
        navDashboard = new Button();
        navAnalytics = new Button();
        navSales = new Button();
        navMaintenance = new Button();
        navCustomer = new Button();
        navReports = new Button();
        sidebarBottomRule = new Panel();
        logout = new Button();
        content.SuspendLayout();
        inputs.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)rating).BeginInit();
        ((System.ComponentModel.ISupportInitialize)maintenance).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cycles).BeginInit();
        ((System.ComponentModel.ISupportInitialize)temperature).BeginInit();
        result.SuspendLayout();
        metricsCard.SuspendLayout();
        note.SuspendLayout();
        chartBox.SuspendLayout();
        sidebar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
        SuspendLayout();
        // 
        // content
        // 
        content.AutoScroll = true;
        content.BackColor = Color.FromArgb(244, 247, 251);
        content.Controls.Add(pageTitle);
        content.Controls.Add(pageSubtitle);
        content.Controls.Add(companyLabel);
        content.Controls.Add(headerRule);
        content.Controls.Add(inputs);
        content.Controls.Add(result);
        content.Controls.Add(metricsCard);
        content.Controls.Add(note);
        content.Controls.Add(chartBox);
        content.Dock = DockStyle.Fill;
        content.Location = new Point(288, 0);
        content.Margin = new Padding(4, 4, 4, 4);
        content.Name = "content";
        content.Size = new Size(1312, 988);
        content.TabIndex = 0;
        // 
        // pageTitle
        // 
        pageTitle.AutoEllipsis = true;
        pageTitle.BackColor = Color.Transparent;
        pageTitle.Font = new Font("Manrope", 23F, FontStyle.Bold);
        pageTitle.ForeColor = Color.FromArgb(7, 22, 41);
        pageTitle.Location = new Point(32, 29);
        pageTitle.Margin = new Padding(4, 0, 4, 0);
        pageTitle.Name = "pageTitle";
        pageTitle.Size = new Size(950, 54);
        pageTitle.TabIndex = 14;
        pageTitle.Text = "Sales Prediction";
        pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pageSubtitle
        // 
        pageSubtitle.AutoEllipsis = true;
        pageSubtitle.BackColor = Color.Transparent;
        pageSubtitle.Font = new Font("DM Sans", 9F);
        pageSubtitle.ForeColor = Color.FromArgb(99, 116, 139);
        pageSubtitle.Location = new Point(34, 85);
        pageSubtitle.Margin = new Padding(4, 0, 4, 0);
        pageSubtitle.Name = "pageSubtitle";
        pageSubtitle.Size = new Size(969, 34);
        pageSubtitle.TabIndex = 15;
        pageSubtitle.Text = "Predict sales volume using trained regression models";
        pageSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // companyLabel
        // 
        companyLabel.AutoEllipsis = true;
        companyLabel.BackColor = Color.Transparent;
        companyLabel.Font = new Font("Manrope", 9F, FontStyle.Bold);
        companyLabel.ForeColor = Color.FromArgb(57, 118, 168);
        companyLabel.Location = new Point(990, 40);
        companyLabel.Margin = new Padding(4, 0, 4, 0);
        companyLabel.Name = "companyLabel";
        companyLabel.Size = new Size(290, 25);
        companyLabel.TabIndex = 16;
        companyLabel.Text = "PERCEPTONER DEFENCE SYSTEMS";
        companyLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // headerRule
        // 
        headerRule.BackColor = Color.FromArgb(229, 231, 235);
        headerRule.Location = new Point(32, 130);
        headerRule.Margin = new Padding(4, 4, 4, 4);
        headerRule.Name = "headerRule";
        headerRule.Size = new Size(1238, 1);
        headerRule.TabIndex = 17;
        // 
        // inputs
        // 
        inputs.BackColor = Color.White;
        inputs.Controls.Add(label1);
        inputs.Controls.Add(label2);
        inputs.Controls.Add(model);
        inputs.Controls.Add(label3);
        inputs.Controls.Add(rating);
        inputs.Controls.Add(label4);
        inputs.Controls.Add(maintenance);
        inputs.Controls.Add(label5);
        inputs.Controls.Add(hours);
        inputs.Controls.Add(label6);
        inputs.Controls.Add(cycles);
        inputs.Controls.Add(label7);
        inputs.Controls.Add(temperature);
        inputs.Controls.Add(predict);
        inputs.Controls.Add(clear);
        inputs.Location = new Point(32, 166);
        inputs.Margin = new Padding(4, 4, 4, 4);
        inputs.Name = "inputs";
        inputs.Size = new Size(525, 672);
        inputs.TabIndex = 18;
        // 
        // label1
        // 
        label1.AutoEllipsis = true;
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Manrope", 11F, FontStyle.Bold);
        label1.ForeColor = Color.FromArgb(7, 22, 41);
        label1.Location = new Point(22, 12);
        label1.Margin = new Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new Size(480, 38);
        label1.TabIndex = 19;
        label1.Text = "Input Parameters";
        label1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label2
        // 
        label2.AutoEllipsis = true;
        label2.BackColor = Color.Transparent;
        label2.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label2.ForeColor = Color.FromArgb(99, 116, 139);
        label2.Location = new Point(25, 71);
        label2.Margin = new Padding(4, 0, 4, 0);
        label2.Name = "label2";
        label2.Size = new Size(225, 28);
        label2.TabIndex = 20;
        label2.Text = "Drone Model";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // model
        // 
        model.BackColor = Color.White;
        model.DropDownStyle = ComboBoxStyle.DropDownList;
        model.Font = new Font("Manrope", 10F);
        model.ForeColor = Color.FromArgb(17, 24, 39);
        model.Items.AddRange(new object[] { "PD-100", "PD-200", "PD-300" });
        model.Location = new Point(25, 102);
        model.Margin = new Padding(4, 4, 4, 4);
        model.Name = "model";
        model.Size = new Size(468, 31);
        model.TabIndex = 21;
        // 
        // label3
        // 
        label3.AutoEllipsis = true;
        label3.BackColor = Color.Transparent;
        label3.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label3.ForeColor = Color.FromArgb(99, 116, 139);
        label3.Location = new Point(25, 164);
        label3.Margin = new Padding(4, 0, 4, 0);
        label3.Name = "label3";
        label3.Size = new Size(225, 28);
        label3.TabIndex = 22;
        label3.Text = "Customer Rating";
        label3.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rating
        // 
        rating.BackColor = Color.White;
        rating.DecimalPlaces = 1;
        rating.Font = new Font("Manrope", 10F);
        rating.ForeColor = Color.FromArgb(17, 24, 39);
        rating.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        rating.Location = new Point(25, 198);
        rating.Margin = new Padding(4, 4, 4, 4);
        rating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
        rating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        rating.Name = "rating";
        rating.Size = new Size(219, 30);
        rating.TabIndex = 23;
        rating.Value = new decimal(new int[] { 45, 0, 0, 65536 });
        // 
        // label4
        // 
        label4.AutoEllipsis = true;
        label4.BackColor = Color.Transparent;
        label4.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label4.ForeColor = Color.FromArgb(99, 116, 139);
        label4.Location = new Point(274, 164);
        label4.Margin = new Padding(4, 0, 4, 0);
        label4.Name = "label4";
        label4.Size = new Size(219, 28);
        label4.TabIndex = 24;
        label4.Text = "Maintenance Count";
        label4.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // maintenance
        // 
        maintenance.BackColor = Color.White;
        maintenance.Font = new Font("Manrope", 10F);
        maintenance.ForeColor = Color.FromArgb(17, 24, 39);
        maintenance.Location = new Point(274, 198);
        maintenance.Margin = new Padding(4, 4, 4, 4);
        maintenance.Name = "maintenance";
        maintenance.Size = new Size(219, 30);
        maintenance.TabIndex = 25;
        maintenance.Value = new decimal(new int[] { 2, 0, 0, 0 });
        // 
        // label5
        // 
        label5.AutoEllipsis = true;
        label5.BackColor = Color.Transparent;
        label5.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label5.ForeColor = Color.FromArgb(99, 116, 139);
        label5.Location = new Point(25, 274);
        label5.Margin = new Padding(4, 0, 4, 0);
        label5.Name = "label5";
        label5.Size = new Size(225, 28);
        label5.TabIndex = 26;
        label5.Text = "Flight Hours";
        label5.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // hours
        // 
        hours.BackColor = Color.White;
        hours.Font = new Font("Manrope", 10F);
        hours.ForeColor = Color.FromArgb(17, 24, 39);
        hours.Location = new Point(25, 306);
        hours.Margin = new Padding(4, 4, 4, 4);
        hours.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        hours.Name = "hours";
        hours.Size = new Size(219, 30);
        hours.TabIndex = 27;
        hours.Value = new decimal(new int[] { 180, 0, 0, 0 });
        // 
        // label6
        // 
        label6.AutoEllipsis = true;
        label6.BackColor = Color.Transparent;
        label6.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label6.ForeColor = Color.FromArgb(99, 116, 139);
        label6.Location = new Point(274, 274);
        label6.Margin = new Padding(4, 0, 4, 0);
        label6.Name = "label6";
        label6.Size = new Size(219, 28);
        label6.TabIndex = 28;
        label6.Text = "Battery Cycles";
        label6.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cycles
        // 
        cycles.BackColor = Color.White;
        cycles.Font = new Font("Manrope", 10F);
        cycles.ForeColor = Color.FromArgb(17, 24, 39);
        cycles.Location = new Point(274, 306);
        cycles.Margin = new Padding(4, 4, 4, 4);
        cycles.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        cycles.Name = "cycles";
        cycles.Size = new Size(219, 30);
        cycles.TabIndex = 29;
        cycles.Value = new decimal(new int[] { 70, 0, 0, 0 });
        // 
        // label7
        // 
        label7.AutoEllipsis = true;
        label7.BackColor = Color.Transparent;
        label7.Font = new Font("Manrope", 9F, FontStyle.Bold);
        label7.ForeColor = Color.FromArgb(99, 116, 139);
        label7.Location = new Point(25, 384);
        label7.Margin = new Padding(4, 0, 4, 0);
        label7.Name = "label7";
        label7.Size = new Size(460, 28);
        label7.TabIndex = 30;
        label7.Text = "Max Engine Temperature";
        label7.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // temperature
        // 
        temperature.BackColor = Color.White;
        temperature.Font = new Font("Manrope", 10F);
        temperature.ForeColor = Color.FromArgb(17, 24, 39);
        temperature.Location = new Point(25, 416);
        temperature.Margin = new Padding(4, 4, 4, 4);
        temperature.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
        temperature.Name = "temperature";
        temperature.Size = new Size(469, 30);
        temperature.TabIndex = 31;
        temperature.Value = new decimal(new int[] { 88, 0, 0, 0 });
        // 
        // predict
        // 
        predict.BackColor = Color.FromArgb(57, 118, 168);
        predict.Cursor = Cursors.Hand;
        predict.FlatAppearance.BorderSize = 0;
        predict.FlatStyle = FlatStyle.Flat;
        predict.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        predict.ForeColor = Color.White;
        predict.Location = new Point(25, 502);
        predict.Margin = new Padding(4, 4, 4, 4);
        predict.Name = "predict";
        predict.Size = new Size(469, 56);
        predict.TabIndex = 32;
        predict.Text = "Predict Sales";
        predict.UseVisualStyleBackColor = false;
        // 
        // clear
        // 
        clear.BackColor = Color.FromArgb(18, 59, 104);
        clear.Cursor = Cursors.Hand;
        clear.FlatAppearance.BorderSize = 0;
        clear.FlatStyle = FlatStyle.Flat;
        clear.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        clear.ForeColor = Color.White;
        clear.Location = new Point(25, 579);
        clear.Margin = new Padding(4, 4, 4, 4);
        clear.Name = "clear";
        clear.Size = new Size(469, 50);
        clear.TabIndex = 33;
        clear.Text = "Clear Inputs";
        clear.UseVisualStyleBackColor = false;
        // 
        // result
        // 
        result.BackColor = Color.White;
        result.Controls.Add(label8);
        result.Controls.Add(prediction);
        result.Controls.Add(modelName);
        result.Controls.Add(metric);
        result.Location = new Point(580, 166);
        result.Margin = new Padding(4, 4, 4, 4);
        result.Name = "result";
        result.Size = new Size(690, 249);
        result.TabIndex = 34;
        // 
        // label8
        // 
        label8.AutoEllipsis = true;
        label8.BackColor = Color.Transparent;
        label8.Font = new Font("Manrope", 11F, FontStyle.Bold);
        label8.ForeColor = Color.FromArgb(7, 22, 41);
        label8.Location = new Point(22, 12);
        label8.Margin = new Padding(4, 0, 4, 0);
        label8.Name = "label8";
        label8.Size = new Size(645, 38);
        label8.TabIndex = 35;
        label8.Text = "Sales Prediction Result";
        label8.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // prediction
        // 
        prediction.AutoEllipsis = true;
        prediction.BackColor = Color.Transparent;
        prediction.Font = new Font("Manrope", 29F, FontStyle.Bold);
        prediction.ForeColor = Color.FromArgb(7, 22, 41);
        prediction.Location = new Point(30, 50);
        prediction.Margin = new Padding(4, 0, 4, 0);
        prediction.Name = "prediction";
        prediction.Size = new Size(619, 73);
        prediction.TabIndex = 36;
        prediction.Text = "Awaiting prediction";
        prediction.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // modelName
        // 
        modelName.AutoEllipsis = true;
        modelName.BackColor = Color.Transparent;
        modelName.Font = new Font("DM Sans", 11F);
        modelName.ForeColor = Color.FromArgb(18, 59, 104);
        modelName.Location = new Point(30, 126);
        modelName.Margin = new Padding(4, 0, 4, 0);
        modelName.Name = "modelName";
        modelName.Size = new Size(612, 38);
        modelName.TabIndex = 37;
        modelName.Text = "Model: Not selected";
        modelName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // metric
        // 
        metric.AutoEllipsis = true;
        metric.BackColor = Color.Transparent;
        metric.Font = new Font("DM Sans", 11F);
        metric.ForeColor = Color.FromArgb(99, 116, 139);
        metric.Location = new Point(30, 171);
        metric.Margin = new Padding(4, 0, 4, 0);
        metric.Name = "metric";
        metric.Size = new Size(608, 35);
        metric.TabIndex = 38;
        metric.Text = "RMSE:    |    R²:";
        metric.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // metricsCard
        // 
        metricsCard.BackColor = Color.White;
        metricsCard.Controls.Add(label9);
        metricsCard.Controls.Add(factors);
        metricsCard.Location = new Point(580, 434);
        metricsCard.Margin = new Padding(4, 4, 4, 4);
        metricsCard.Name = "metricsCard";
        metricsCard.Size = new Size(690, 164);
        metricsCard.TabIndex = 39;
        // 
        // label9
        // 
        label9.AutoEllipsis = true;
        label9.BackColor = Color.Transparent;
        label9.Font = new Font("Manrope", 11F, FontStyle.Bold);
        label9.ForeColor = Color.FromArgb(7, 22, 41);
        label9.Location = new Point(22, 12);
        label9.Margin = new Padding(4, 0, 4, 0);
        label9.Name = "label9";
        label9.Size = new Size(645, 38);
        label9.TabIndex = 40;
        label9.Text = "Top Input Factors";
        label9.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // factors
        // 
        factors.AutoEllipsis = true;
        factors.BackColor = Color.Transparent;
        factors.Font = new Font("DM Sans", 11F);
        factors.ForeColor = Color.FromArgb(18, 59, 104);
        factors.Location = new Point(25, 58);
        factors.Margin = new Padding(4, 0, 4, 0);
        factors.Name = "factors";
        factors.Size = new Size(628, 68);
        factors.TabIndex = 41;
        factors.Text = "Run a prediction to view the model factors";
        factors.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // note
        // 
        note.BackColor = Color.White;
        note.Controls.Add(label10);
        note.Controls.Add(status);
        note.Location = new Point(580, 615);
        note.Margin = new Padding(4, 4, 4, 4);
        note.Name = "note";
        note.Size = new Size(690, 224);
        note.TabIndex = 42;
        // 
        // label10
        // 
        label10.AutoEllipsis = true;
        label10.BackColor = Color.Transparent;
        label10.Font = new Font("Manrope", 11F, FontStyle.Bold);
        label10.ForeColor = Color.FromArgb(7, 22, 41);
        label10.Location = new Point(22, 12);
        label10.Margin = new Padding(4, 0, 4, 0);
        label10.Name = "label10";
        label10.Size = new Size(645, 38);
        label10.TabIndex = 43;
        label10.Text = "Model Evaluation";
        label10.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // status
        // 
        status.AutoEllipsis = true;
        status.BackColor = Color.Transparent;
        status.Font = new Font("DM Sans", 11F);
        status.ForeColor = Color.FromArgb(18, 59, 104);
        status.Location = new Point(25, 58);
        status.Margin = new Padding(4, 0, 4, 0);
        status.Name = "status";
        status.Size = new Size(632, 125);
        status.TabIndex = 44;
        status.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chartBox
        // 
        chartBox.BackColor = Color.White;
        chartBox.Controls.Add(label11);
        chartBox.Controls.Add(chart);
        chartBox.Location = new Point(32, 859);
        chartBox.Margin = new Padding(4, 4, 4, 4);
        chartBox.Name = "chartBox";
        chartBox.Size = new Size(1238, 318);
        chartBox.TabIndex = 45;
        // 
        // label11
        // 
        label11.AutoEllipsis = true;
        label11.BackColor = Color.Transparent;
        label11.Font = new Font("Manrope", 11F, FontStyle.Bold);
        label11.ForeColor = Color.FromArgb(7, 22, 41);
        label11.Location = new Point(22, 12);
        label11.Margin = new Padding(4, 0, 4, 0);
        label11.Name = "label11";
        label11.Size = new Size(1192, 38);
        label11.TabIndex = 46;
        label11.Text = "Historical Sales Volume";
        label11.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chart
        // 
        chart.BackColor = Color.White;
        chart.Font = new Font("DM Sans", 9F);
        chart.LineMode = true;
        chart.Location = new Point(19, 52);
        chart.Margin = new Padding(4, 4, 4, 4);
        chart.Name = "chart";
        chart.Size = new Size(1199, 241);
        chart.TabIndex = 47;
        // 
        // sidebar
        // 
        sidebar.BackColor = Color.FromArgb(7, 22, 41);
        sidebar.Controls.Add(logo);
        sidebar.Controls.Add(brandTitle);
        sidebar.Controls.Add(brandSubtitle);
        sidebar.Controls.Add(sidebarTopRule);
        sidebar.Controls.Add(navDashboard);
        sidebar.Controls.Add(navAnalytics);
        sidebar.Controls.Add(navSales);
        sidebar.Controls.Add(navMaintenance);
        sidebar.Controls.Add(navCustomer);
        sidebar.Controls.Add(navReports);
        sidebar.Controls.Add(sidebarBottomRule);
        sidebar.Controls.Add(logout);
        sidebar.Dock = DockStyle.Left;
        sidebar.Location = new Point(0, 0);
        sidebar.Margin = new Padding(4, 4, 4, 4);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(288, 988);
        sidebar.TabIndex = 1;
        // 
        // logo
        // 
        logo.Image = (Image)resources.GetObject("logo.Image");
        logo.Location = new Point(22, 34);
        logo.Margin = new Padding(4, 4, 4, 4);
        logo.Name = "logo";
        logo.Size = new Size(59, 59);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.TabIndex = 2;
        logo.TabStop = false;
        // 
        // brandTitle
        // 
        brandTitle.AutoEllipsis = true;
        brandTitle.BackColor = Color.Transparent;
        brandTitle.Font = new Font("Manrope", 20F, FontStyle.Bold);
        brandTitle.ForeColor = Color.White;
        brandTitle.Location = new Point(88, 34);
        brandTitle.Margin = new Padding(4, 0, 4, 0);
        brandTitle.Name = "brandTitle";
        brandTitle.Size = new Size(184, 44);
        brandTitle.TabIndex = 3;
        brandTitle.Text = "AERION";
        brandTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // brandSubtitle
        // 
        brandSubtitle.AutoEllipsis = true;
        brandSubtitle.BackColor = Color.Transparent;
        brandSubtitle.Font = new Font("DM Sans", 8F);
        brandSubtitle.ForeColor = Color.FromArgb(169, 213, 242);
        brandSubtitle.Location = new Point(90, 76);
        brandSubtitle.Margin = new Padding(4, 0, 4, 0);
        brandSubtitle.Name = "brandSubtitle";
        brandSubtitle.Size = new Size(185, 30);
        brandSubtitle.TabIndex = 4;
        brandSubtitle.Text = "DRONE ANALYTICS";
        brandSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // sidebarTopRule
        // 
        sidebarTopRule.BackColor = Color.FromArgb(18, 59, 104);
        sidebarTopRule.Location = new Point(31, 141);
        sidebarTopRule.Margin = new Padding(4, 4, 4, 4);
        sidebarTopRule.Name = "sidebarTopRule";
        sidebarTopRule.Size = new Size(222, 1);
        sidebarTopRule.TabIndex = 5;
        // 
        // navDashboard
        // 
        navDashboard.BackColor = Color.FromArgb(7, 22, 41);
        navDashboard.Cursor = Cursors.Hand;
        navDashboard.FlatAppearance.BorderSize = 0;
        navDashboard.FlatStyle = FlatStyle.Flat;
        navDashboard.Font = new Font("Manrope", 10F);
        navDashboard.ForeColor = Color.White;
        navDashboard.Location = new Point(22, 175);
        navDashboard.Margin = new Padding(4, 4, 4, 4);
        navDashboard.Name = "navDashboard";
        navDashboard.Size = new Size(245, 56);
        navDashboard.TabIndex = 6;
        navDashboard.Text = "  Dashboard";
        navDashboard.TextAlign = ContentAlignment.MiddleLeft;
        navDashboard.UseVisualStyleBackColor = false;
        // 
        // navAnalytics
        // 
        navAnalytics.BackColor = Color.FromArgb(7, 22, 41);
        navAnalytics.Cursor = Cursors.Hand;
        navAnalytics.FlatAppearance.BorderSize = 0;
        navAnalytics.FlatStyle = FlatStyle.Flat;
        navAnalytics.Font = new Font("Manrope", 10F);
        navAnalytics.ForeColor = Color.White;
        navAnalytics.Location = new Point(22, 255);
        navAnalytics.Margin = new Padding(4, 4, 4, 4);
        navAnalytics.Name = "navAnalytics";
        navAnalytics.Size = new Size(245, 56);
        navAnalytics.TabIndex = 7;
        navAnalytics.Text = "  Data Analytics";
        navAnalytics.TextAlign = ContentAlignment.MiddleLeft;
        navAnalytics.UseVisualStyleBackColor = false;
        // 
        // navSales
        // 
        navSales.BackColor = Color.FromArgb(57, 118, 168);
        navSales.Cursor = Cursors.Hand;
        navSales.FlatAppearance.BorderSize = 0;
        navSales.FlatStyle = FlatStyle.Flat;
        navSales.Font = new Font("Manrope", 10F, FontStyle.Bold);
        navSales.ForeColor = Color.White;
        navSales.Location = new Point(22, 335);
        navSales.Margin = new Padding(4, 4, 4, 4);
        navSales.Name = "navSales";
        navSales.Size = new Size(245, 56);
        navSales.TabIndex = 8;
        navSales.Text = "  Sales Prediction";
        navSales.TextAlign = ContentAlignment.MiddleLeft;
        navSales.UseVisualStyleBackColor = false;
        // 
        // navMaintenance
        // 
        navMaintenance.BackColor = Color.FromArgb(7, 22, 41);
        navMaintenance.Cursor = Cursors.Hand;
        navMaintenance.FlatAppearance.BorderSize = 0;
        navMaintenance.FlatStyle = FlatStyle.Flat;
        navMaintenance.Font = new Font("Manrope", 10F);
        navMaintenance.ForeColor = Color.White;
        navMaintenance.Location = new Point(22, 415);
        navMaintenance.Margin = new Padding(4, 4, 4, 4);
        navMaintenance.Name = "navMaintenance";
        navMaintenance.Size = new Size(245, 56);
        navMaintenance.TabIndex = 9;
        navMaintenance.Text = "  Maintenance";
        navMaintenance.TextAlign = ContentAlignment.MiddleLeft;
        navMaintenance.UseVisualStyleBackColor = false;
        // 
        // navCustomer
        // 
        navCustomer.BackColor = Color.FromArgb(7, 22, 41);
        navCustomer.Cursor = Cursors.Hand;
        navCustomer.FlatAppearance.BorderSize = 0;
        navCustomer.FlatStyle = FlatStyle.Flat;
        navCustomer.Font = new Font("Manrope", 10F);
        navCustomer.ForeColor = Color.White;
        navCustomer.Location = new Point(22, 495);
        navCustomer.Margin = new Padding(4, 4, 4, 4);
        navCustomer.Name = "navCustomer";
        navCustomer.Size = new Size(245, 56);
        navCustomer.TabIndex = 10;
        navCustomer.Text = "  Customer Insights";
        navCustomer.TextAlign = ContentAlignment.MiddleLeft;
        navCustomer.UseVisualStyleBackColor = false;
        // 
        // navReports
        // 
        navReports.BackColor = Color.FromArgb(7, 22, 41);
        navReports.Cursor = Cursors.Hand;
        navReports.FlatAppearance.BorderSize = 0;
        navReports.FlatStyle = FlatStyle.Flat;
        navReports.Font = new Font("Manrope", 10F);
        navReports.ForeColor = Color.White;
        navReports.Location = new Point(22, 575);
        navReports.Margin = new Padding(4, 4, 4, 4);
        navReports.Name = "navReports";
        navReports.Size = new Size(245, 56);
        navReports.TabIndex = 11;
        navReports.Text = "  Reports";
        navReports.TextAlign = ContentAlignment.MiddleLeft;
        navReports.UseVisualStyleBackColor = false;
        // 
        // sidebarBottomRule
        // 
        sidebarBottomRule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        sidebarBottomRule.BackColor = Color.FromArgb(18, 59, 104);
        sidebarBottomRule.Location = new Point(31, 875);
        sidebarBottomRule.Margin = new Padding(4, 4, 4, 4);
        sidebarBottomRule.Name = "sidebarBottomRule";
        sidebarBottomRule.Size = new Size(222, 1);
        sidebarBottomRule.TabIndex = 12;
        // 
        // logout
        // 
        logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        logout.BackColor = Color.FromArgb(7, 22, 41);
        logout.Cursor = Cursors.Hand;
        logout.FlatAppearance.BorderSize = 0;
        logout.FlatStyle = FlatStyle.Flat;
        logout.Font = new Font("Manrope", 9.4F, FontStyle.Bold);
        logout.ForeColor = Color.White;
        logout.Location = new Point(22, 891);
        logout.Margin = new Padding(4, 4, 4, 4);
        logout.Name = "logout";
        logout.Size = new Size(245, 54);
        logout.TabIndex = 13;
        logout.Text = "  Log Out";
        logout.TextAlign = ContentAlignment.MiddleLeft;
        logout.UseVisualStyleBackColor = false;
        // 
        // SalesForm
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 251);
        ClientSize = new Size(1600, 988);
        Controls.Add(content);
        Controls.Add(sidebar);
        Font = new Font("Manrope", 10F);
        Margin = new Padding(4, 4, 4, 4);
        MinimumSize = new Size(1396, 888);
        Name = "SalesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AERION | Sales Prediction";
        content.ResumeLayout(false);
        inputs.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)rating).EndInit();
        ((System.ComponentModel.ISupportInitialize)maintenance).EndInit();
        ((System.ComponentModel.ISupportInitialize)hours).EndInit();
        ((System.ComponentModel.ISupportInitialize)cycles).EndInit();
        ((System.ComponentModel.ISupportInitialize)temperature).EndInit();
        result.ResumeLayout(false);
        metricsCard.ResumeLayout(false);
        note.ResumeLayout(false);
        chartBox.ResumeLayout(false);
        sidebar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)logo).EndInit();
        ResumeLayout(false);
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
    private Panel inputs;
    private Label label1;
    private Label label2;
    private ComboBox model;
    private Label label3;
    private NumericUpDown rating;
    private Label label4;
    private NumericUpDown maintenance;
    private Label label5;
    private NumericUpDown hours;
    private Label label6;
    private NumericUpDown cycles;
    private Label label7;
    private NumericUpDown temperature;
    private Button predict;
    private Button clear;
    private Panel result;
    private Label label8;
    private Label prediction;
    private Label modelName;
    private Label metric;
    private Panel metricsCard;
    private Label label9;
    private Label factors;
    private Panel note;
    private Label label10;
    private Label status;
    private Panel chartBox;
    private Label label11;
    private GraphPanel chart;
}
