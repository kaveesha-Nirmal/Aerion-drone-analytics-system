using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Globalization;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class MaintenanceForm : Form
{

    public MaintenanceForm()
    {
        InitializeComponent();
    }

    private bool runtimeInitialized;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (runtimeInitialized || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;
        runtimeInitialized = true;
        if (chart == null && chartCard != null)
        {
            chart = new GraphPanel { Name = "chart", Location = new Point(14, 44), Size = new Size(961, 170), TabIndex = 48 };
            chartCard.Controls.Add(chart);
        }
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        try { if (chart != null) chart.Points = CsvData.Series(PythonService.DataFile("maintenance_summary.csv"), "Maintenance_Attention_Level", "Drone_Records"); }
        catch { }
    }

    private void BindRuntimeEvents()
    {
        check.Click += Check_Click;
        reset.Click += (_, _) => { model.SelectedIndex = 0; hours.Value = 180; cycles.Value = 70; temperature.Value = 88; count.Value = 2; lastDate.Value = new DateTime(2023, 10, 20); };
        FormNavigation.Bind(navDashboard, "Dashboard", "Maintenance");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Maintenance");
        FormNavigation.Bind(navSales, "Sales Prediction", "Maintenance");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Maintenance");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Maintenance");
        FormNavigation.Bind(navReports, "Reports", "Maintenance");
        logout.Click += (_, _) => AppFlow.Current.Logout();
    }

    private void ApplyRuntimeAppearance()
    {
        Ui.Round(navDashboard, 9);
        Ui.Round(navAnalytics, 9);
        Ui.Round(navSales, 9);
        Ui.Round(navMaintenance, 9);
        Ui.Round(navCustomer, 9);
        Ui.Round(navReports, 9);
        Ui.Round(logout, 9);
        Ui.Round(card, 13);
        Ui.Round(check, 9);
        Ui.Round(reset, 9);
        Ui.Round(riskCard, 13);
        Ui.Round(advice, 13);
        Ui.Round(history, 13);
        Ui.Round(chartCard, 13);
    }


    private async void Check_Click(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        button.Enabled = false;
        try
        {
            var values = new[] { model.Text, hours.Value.ToString(CultureInfo.InvariantCulture), cycles.Value.ToString(CultureInfo.InvariantCulture), temperature.Value.ToString(CultureInfo.InvariantCulture), count.Value.ToString(CultureInfo.InvariantCulture), lastDate.Value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture) };
            var result = await PythonService.Request("predict_maintenance.py", "maintenance_input.txt", string.Join(",", values), "maintenance_output.txt");
            attention.Text = result.GetValueOrDefault("AttentionLevel", "Unknown");
            attention.ForeColor = attention.Text == "High Attention" ? Color.Firebrick : Ui.Navy;
            score.Text = "Risk Score: " + result.GetValueOrDefault("RiskScore", "-") + " / 4";
            reasons.Text = result.GetValueOrDefault("RiskFactors", "");
            recommendation.Text = result.GetValueOrDefault("Recommendation", "");
            classification.Text = "History category: " + result.GetValueOrDefault("HistoryPrediction", "Unknown");
            evaluation.Text = "Model: " + result.GetValueOrDefault("Model", "") + "   |   F1: " + result.GetValueOrDefault("ModelF1", "N/A");
        }
        catch (Exception error) { Ui.Error(error); }
        finally { button.Enabled = true; }
    }

    private void content_Paint(object sender, PaintEventArgs e)
    {

    }
}
