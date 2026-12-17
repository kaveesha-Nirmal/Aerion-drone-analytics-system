using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Globalization;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class SalesForm : Form
{

    public SalesForm()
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
        if (chart == null && chartBox != null)
        {
            chart = new GraphPanel { Name = "chart", Location = new Point(15, 42), Size = new Size(959, 193), LineMode = true, TabIndex = 47 };
            chartBox.Controls.Add(chart);
        }
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        try
        {
            if (chart != null) chart.Points = CsvData.Series(PythonService.DataFile("sales_by_date.csv"), "Sale_Date", "Total_Sales_Volume");
            var table = CsvData.Read(PythonService.ReportFile("sales_model_metrics.csv"));
            status.Text = string.Join(Environment.NewLine, table.Rows.Cast<System.Data.DataRow>().Take(4).Select(r => CsvData.Text(r, "Model") + "   R²: " + CsvData.Text(r, "R2")));
        }
        catch { status.Text = "Run Python initialization to load model evaluation"; }
    }

    private void BindRuntimeEvents()
    {
        predict.Click += Predict_Click;
        clear.Click += (_, _) => { model.SelectedIndex = 0; rating.Value = 4.5M; maintenance.Value = 2; hours.Value = 180; cycles.Value = 70; temperature.Value = 88; };
        FormNavigation.Bind(navDashboard, "Dashboard", "Sales Prediction");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Sales Prediction");
        FormNavigation.Bind(navSales, "Sales Prediction", "Sales Prediction");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Sales Prediction");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Sales Prediction");
        FormNavigation.Bind(navReports, "Reports", "Sales Prediction");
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
        Ui.Round(inputs, 13);
        Ui.Round(predict, 9);
        Ui.Round(clear, 9);
        Ui.Round(result, 13);
        Ui.Round(metricsCard, 13);
        Ui.Round(note, 13);
        Ui.Round(chartBox, 13);
    }


    private async void Predict_Click(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        button.Enabled = false;
        try
        {
            var values = new[] { model.Text, rating.Value.ToString(CultureInfo.InvariantCulture), maintenance.Value.ToString(CultureInfo.InvariantCulture), hours.Value.ToString(CultureInfo.InvariantCulture), cycles.Value.ToString(CultureInfo.InvariantCulture), temperature.Value.ToString(CultureInfo.InvariantCulture) };
            var result = await PythonService.Request("predict_sales.py", "sales_input.txt", string.Join(",", values), "sales_output.txt");
            prediction.Text = result.GetValueOrDefault("PredictedSalesVolume", "Not available") + " units";
            modelName.Text = "Model: " + result.GetValueOrDefault("Model", "Unknown");
            metric.Text = "RMSE: " + result.GetValueOrDefault("RMSE", "N/A") + "    |    R²: " + result.GetValueOrDefault("R2", "N/A");
            factors.Text = result.GetValueOrDefault("TopFeatures", "No factors available");
        }
        catch (Exception error) { Ui.Error(error); }
        finally { button.Enabled = true; }
    }
}
