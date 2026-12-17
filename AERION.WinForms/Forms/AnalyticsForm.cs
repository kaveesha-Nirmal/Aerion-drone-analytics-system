using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class AnalyticsForm : Form
{
    private DataTable? source;

    public AnalyticsForm()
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
            chart = new GraphPanel { Name = "chart", Location = new Point(14, 44), Size = new Size(960, 206), TabIndex = 41 };
            chartCard.Controls.Add(chart);
        }
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        LoadData();
    }

    private void BindRuntimeEvents()
    {
        apply.Click += (_, _) => ApplyFilter();
        reset.Click += (_, _) => { model.SelectedIndex = 0; region.SelectedIndex = 0; ApplyFilter(); };
        chartType.SelectedIndexChanged += (_, _) => LoadChart();
        FormNavigation.Bind(navDashboard, "Dashboard", "Data Analytics");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Data Analytics");
        FormNavigation.Bind(navSales, "Sales Prediction", "Data Analytics");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Data Analytics");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Data Analytics");
        FormNavigation.Bind(navReports, "Reports", "Data Analytics");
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
        Ui.Round(apply, 9);
        Ui.Round(reset, 9);
        Ui.Round(panel4, 13);
        Ui.Round(panel6, 13);
        Ui.Round(panel8, 13);
        Ui.Round(panel10, 13);
        Ui.Round(chartCard, 13);
        Ui.Round(tableCard, 13);
    }


    private void LoadData()
    {
        try
        {
            source = CsvData.Read(PythonService.DataFile("drone_processed.csv"));
            grid.DataSource = source.DefaultView;
            var ids = source.Rows.Cast<DataRow>().Select(x => CsvData.Text(x, "Drone_ID")).ToList();
            duplicates.Text = (ids.Count - ids.Distinct().Count()).ToString();
            missing.Text = source.Rows.Cast<DataRow>().Sum(x => x.ItemArray.Count(v => v == DBNull.Value || string.IsNullOrWhiteSpace(v?.ToString()))).ToString("N0");
            ApplyFilter();
            LoadChart();
        }
        catch (Exception error) { Ui.Error(error); }
    }

    private void ApplyFilter()
    {
        if (source == null) return;
        var filters = new List<string>();
        if (model.SelectedIndex > 0) filters.Add("Model = '" + model.Text.Replace("'", "''") + "'");
        if (region.SelectedIndex > 0) filters.Add("Sales_Region = '" + region.Text.Replace("'", "''") + "'");
        source.DefaultView.RowFilter = string.Join(" AND ", filters);
        count.Text = source.DefaultView.Count.ToString("N0");
        var rows = source.DefaultView.Cast<DataRowView>().ToList();
        average.Text = rows.Count == 0 ? "0" : rows.Average(r => CsvData.Number(r.Row, "Sales_Volume")).ToString("N2");
    }

    private void LoadChart()
    {
        try
        {
            var selection = chartType.Text;
            chart.LineMode = selection == "Sales by Date";
            chart.Points = selection switch
            {
                "Sales by Model" => CsvData.Series(PythonService.DataFile("sales_by_model.csv"), "Model", "Total_Sales_Volume"),
                "Sales by Region" => CsvData.Series(PythonService.DataFile("sales_by_region.csv"), "Sales_Region", "Total_Sales_Volume"),
                "Sales by Date" => CsvData.Series(PythonService.DataFile("sales_by_date.csv"), "Sale_Date", "Total_Sales_Volume"),
                "Rating Segments" => CsvData.Series(PythonService.DataFile("customer_segment_distribution.csv"), "Segment", "Records"),
                "Maintenance Levels" => CsvData.Series(PythonService.DataFile("maintenance_summary.csv"), "Maintenance_Attention_Level", "Drone_Records"),
                _ => CsvData.Series(PythonService.DataFile("model_operational_summary.csv"), "Model", "Average_Flight_Hours")
            };
            chart.Invalidate();
        }
        catch (Exception error) { Ui.Error(error); }
    }
}
