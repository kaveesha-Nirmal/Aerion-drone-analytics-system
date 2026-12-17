using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Forms;

namespace AERION.WinForms.Services;

public sealed class AppFlow : ApplicationContext
{
    public static AppFlow Current { get; private set; } = null!;

    public AppFlow()
    {
        Current = this;
        MainForm = new LoginForm();
        MainForm.Show();
    }

    public void Open(Form form)
    {
        var previous = MainForm;
        MainForm = form;
        form.Show();
        previous?.Close();
    }

    public void Logout()
    {
        Open(new LoginForm());
    }
}
