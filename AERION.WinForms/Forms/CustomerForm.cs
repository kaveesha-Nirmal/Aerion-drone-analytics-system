using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Globalization;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class CustomerForm : Form
{

    public CustomerForm()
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
        if (chart == null && distribution != null)
        {
            chart = new GraphPanel { Name = "chart", Location = new Point(15, 47), Size = new Size(960, 251), TabIndex = 30 };
            distribution.Controls.Add(chart);
        }
        BindRuntimeEvents();
        ApplyRuntimeAppearance();

        try { if (chart != null) chart.Points = CsvData.Series(PythonService.DataFile("customer_segment_distribution.csv"), "Segment", "Records"); }
        catch { }
    }

    private void BindRuntimeEvents()
    {
        analyse.Click += Analyse_Click;
        FormNavigation.Bind(navDashboard, "Dashboard", "Customer Insights");
        FormNavigation.Bind(navAnalytics, "Data Analytics", "Customer Insights");
        FormNavigation.Bind(navSales, "Sales Prediction", "Customer Insights");
        FormNavigation.Bind(navMaintenance, "Maintenance", "Customer Insights");
        FormNavigation.Bind(navCustomer, "Customer Insights", "Customer Insights");
        FormNavigation.Bind(navReports, "Reports", "Customer Insights");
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
        Ui.Round(input, 13);
        Ui.Round(analyse, 9);
        Ui.Round(result, 13);
        Ui.Round(distribution, 13);
        Ui.Round(details, 13);
    }


    private async void Analyse_Click(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        button.Enabled = false;
        try
        {
            var result = await PythonService.Request("customer_segmentation.py", "customer_input.txt", rating.Value.ToString(CultureInfo.InvariantCulture), "customer_output.txt");
            segment.Text = result.GetValueOrDefault("CustomerSegment", "Unknown");
            description.Text = result.GetValueOrDefault("Description", "");
            segmentCount.Text = "Records in segment: " + result.GetValueOrDefault("SegmentRecords", "0");
        }
        catch (Exception error) { Ui.Error(error); }
        finally { button.Enabled = true; }
    }
}
