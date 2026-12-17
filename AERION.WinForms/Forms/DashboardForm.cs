using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class DashboardForm : Form
{

    public DashboardForm()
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
        if (modelChart == null && a != null) { modelChart = new GraphPanel { Name = "modelChart", Location = new Point(12, 46), Size = new Size(459, 209), TabIndex = 36 }; a.Controls.Add(modelChart); }
        if (trendChart == null && b != null) { trendChart = new GraphPanel { Name = "trendChart", Location = new Point(12, 46), Size = new Size(464, 209), LineMode = true, TabIndex = 39 }; b.Controls.Add(trendChart); }
        if (regionChart == null && c != null) { regionChart = new GraphPanel { Name = "regionChart", Location = new Point(12, 43), Size = new Size(459, 170), TabIndex = 42 }; c.Controls.Add(regionChart); }
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        LoadData();
    }

    private void BindRuntimeEvents()
    {
        upload.Click += Upload_Click;
        salesButton.Click += (_, _) => AppFlow.Current.Open(new SalesForm());
        maintenanceButton.Click += (_, _) => AppFlow.Current.Open(new MaintenanceForm());
        customerButton.Click += (_, _) => AppFlow.Current.Open(new CustomerForm());
        reportsButton.Click += (_, _) => AppFlow.Current.Open(new ReportsForm());
        FormNavigation.Bind(navDashboard, "Dashboard", "Dashboard");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Dashboard");
        FormNavigation.Bind(navSales, "Sales Prediction", "Dashboard");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Dashboard");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Dashboard");
        FormNavigation.Bind(navReports, "Reports", "Dashboard");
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
        Ui.Round(upload, 9);
        Ui.Round(panel2, 13);
        Ui.Round(panel4, 13);
        Ui.Round(panel6, 13);
        Ui.Round(panel8, 13);
        Ui.Round(a, 13);
        Ui.Round(b, 13);
        Ui.Round(c, 13);
        Ui.Round(d, 13);
        Ui.Round(salesButton, 9);
        Ui.Round(maintenanceButton, 9);
        Ui.Round(customerButton, 9);
        Ui.Round(reportsButton, 9);
    }


    private void LoadData()
    {
        try
        {
            var table = CsvData.Read(PythonService.DataFile("dashboard_summary.csv"));
            var row = table.Rows[0];
            sales.Text = CsvData.Number(row, "sales_volume_total").ToString("N0");
            rating.Text = CsvData.Number(row, "average_customer_rating").ToString("N2") + " / 5";
            records.Text = CsvData.Number(row, "record_count").ToString("N0");
            models.Text = CsvData.Number(row, "drone_model_count").ToString("00");
            modelChart.Points = CsvData.Series(PythonService.DataFile("sales_by_model.csv"), "Model", "Total_Sales_Volume");
            trendChart.Points = CsvData.Series(PythonService.DataFile("sales_by_date.csv"), "Sale_Date", "Total_Sales_Volume");
            regionChart.Points = CsvData.Series(PythonService.DataFile("sales_by_region.csv"), "Sales_Region", "Total_Sales_Volume");
            modelChart.Invalidate();
            trendChart.Invalidate();
            regionChart.Invalidate();
            status.Text = records.Text + " records available   |   " + modelChart.Points.Count + " models in summary";
        }
        catch (Exception error)
        {
            status.Text = "Data could not be loaded";
            Ui.Error(error);
        }
    }

    private async void Upload_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv", Title = "Select drone dataset" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        var button = (Button)sender!;
        button.Enabled = false;
        status.Text = "Checking dataset and updating models";
        try
        {
            await PythonService.Run("refresh_dataset.py", dialog.FileName);
            LoadData();
            MessageBox.Show("Dataset updated successfully", "AERION", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error) { status.Text = "Dataset update failed"; Ui.Error(error); }
        finally { button.Enabled = true; }
    }
}
