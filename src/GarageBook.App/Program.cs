using GarageBook.App.Helpers;
using GarageBook.Core.Services;
using GarageBook.Core.Storage;

namespace GarageBook.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Two open windows would overwrite each other's data, so only one is allowed.
        using var mutex = new Mutex(true, "GarageBook.SingleInstance", out bool isFirst);
        if (!isFirst)
        {
            MessageBox.Show("GarageBook is already open.", "GarageBook");
            return;
        }

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += (_, e) => Ui.ShowError(e.Exception);

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GarageBook");
        string dataFile = Path.Combine(folder, "data.json");

        var workshop = new Workshop(new JsonDataStore(dataFile));
        Application.Run(new MainForm(new AppServices(workshop, dataFile)));
    }
}
