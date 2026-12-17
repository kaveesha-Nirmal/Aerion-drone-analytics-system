using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class ReportsForm : Form
{

    public ReportsForm()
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
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        LoadSummary();
    }

    private void BindRuntimeEvents()
    {
        generate.Click += Generate_Click;
        export.Click += Export_Click;
        FormNavigation.Bind(navDashboard, "Dashboard", "Reports");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Reports");
        FormNavigation.Bind(navSales, "Sales Prediction", "Reports");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Reports");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Reports");
        FormNavigation.Bind(navReports, "Reports", "Reports");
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
        Ui.Round(generate, 9);
        Ui.Round(export, 9);
        Ui.Round(panel1, 13);
        Ui.Round(panel3, 13);
        Ui.Round(panel5, 13);
        Ui.Round(panel7, 13);
        Ui.Round(details, 13);
    }


    private void LoadSummary()
    {
        try
        {
            var data = CsvData.Read(PythonService.DataFile("dashboard_summary.csv")).Rows[0];
            total.Text = CsvData.Number(data, "sales_volume_total").ToString("N0");
            attention.Text = CsvData.Number(data, "high_attention_count").ToString("N0");
            topModel.Text = CsvData.Text(CsvData.Read(PythonService.DataFile("sales_by_model.csv")).Rows[0], "Model");
            region.Text = CsvData.Text(CsvData.Read(PythonService.DataFile("sales_by_region.csv")).Rows[0], "Sales_Region");
            var path = PythonService.OutputFile("analytics_report.txt");
            if (File.Exists(path)) report.Text = File.ReadAllText(path);
            status.Text = "Analysis data loaded";
        }
        catch (Exception error) { Ui.Error(error); }
    }

    private async void Generate_Click(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        button.Enabled = false;
        try
        {
            await PythonService.Run("generate_report.py");
            report.Text = await File.ReadAllTextAsync(PythonService.OutputFile("analytics_report.txt"));
            status.Text = "Report generated successfully";
        }
        catch (Exception error) { Ui.Error(error); }
        finally { button.Enabled = true; }
    }

    private async void Export_Click(object? sender, EventArgs e)
    {
        if (report.TextLength == 0)
        {
            MessageBox.Show("Generate a report before exporting", "AERION");
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Title = "Save analytics report",
            FileName = "AERION_Analytics_Report.txt",
            Filter = "Text document (*.txt)|*.txt"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            await File.WriteAllTextAsync(dialog.FileName, report.Text);
            status.Text = "Report saved: " + Path.GetFileName(dialog.FileName);
        }
        catch (Exception error) { Ui.Error(error); }
    }
}
