using System.Drawing;
using System.Windows.Forms;
using AERION.WinForms.Services;

namespace AERION.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AppFlow());
    }
}
