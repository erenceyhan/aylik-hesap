using System.Globalization;

namespace AylikHesap;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("tr-TR");

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.ToString(),
                "Uygulama Hatasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
