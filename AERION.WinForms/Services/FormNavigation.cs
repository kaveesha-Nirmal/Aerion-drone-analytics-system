using System.Windows.Forms;
using AERION.WinForms.Forms;

namespace AERION.WinForms.Services;

/// <summary>Runtime navigation for the ordinary buttons declared in each form designer.</summary>
internal static class FormNavigation
{
    internal static void Bind(Button button, string destination, string current)
    {
        button.Click += (_, _) =>
        {
            if (destination == current) return;
            Form screen = destination switch
            {
                "Dashboard" => new DashboardForm(),
                "Data Analytics" => new AnalyticsForm(),
                "Sales Prediction" => new SalesForm(),
                "Maintenance" => new MaintenanceForm(),
                "Customer Insights" => new CustomerForm(),
                _ => new ReportsForm()
            };
            AppFlow.Current.Open(screen);
        };
    }
}
