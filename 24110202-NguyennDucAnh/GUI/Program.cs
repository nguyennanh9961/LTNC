using System.Globalization;

namespace GUI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("vi-VN");
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
