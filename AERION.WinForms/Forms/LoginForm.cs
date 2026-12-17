using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using AERION.WinForms.Controls;
using AERION.WinForms.Services;

namespace AERION.WinForms.Forms;

public sealed partial class LoginForm : Form
{

    public LoginForm()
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
    }

    private void BindRuntimeEvents()
    {
        login.Click += (_, _) => SignIn();
        password.KeyDown += (_, args) => { if (args.KeyCode == Keys.Enter) SignIn(); };
    }

    private void ApplyRuntimeAppearance()
    {
        Ui.Round(card, 18);
        Ui.Round(login, 9);
    }


    private void SignIn()
    {
        // Credentials are supplied locally through environment variables.
        // No default credentials are embedded in the public source code.
        var expectedUsername = Environment.GetEnvironmentVariable("AERION_DEMO_USERNAME");
        var expectedPassword = Environment.GetEnvironmentVariable("AERION_DEMO_PASSWORD");

        var credentialsConfigured =
            !string.IsNullOrWhiteSpace(expectedUsername) &&
            !string.IsNullOrEmpty(expectedPassword);

        var credentialsMatch = credentialsConfigured &&
            string.Equals(username.Text.Trim(), expectedUsername, StringComparison.Ordinal) &&
            string.Equals(password.Text, expectedPassword, StringComparison.Ordinal);

        if (credentialsMatch)
            AppFlow.Current.Open(new DashboardForm());
        else
            message.Text = credentialsConfigured
                ? "Invalid username or password"
                : "Login is not configured. Set AERION_DEMO_USERNAME and AERION_DEMO_PASSWORD.";
    }
}
