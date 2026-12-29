using GarageBook.App.Helpers;
using GarageBook.Core.Models;

namespace GarageBook.App.Pages;

public partial class SettingsPage : UserControl, IPage
{
    private const string JsonFilter = "GarageBook backup (*.json)|*.json";

    private readonly AppServices _services;

    public SettingsPage(AppServices services)
    {
        InitializeComponent();
        _services = services;
        txtPath.Text = services.DataFile;
    }

    public void RefreshPage()
    {
        var settings = _services.Settings.Current;
        txtName.Text = settings.WorkshopName;
        numVat.Value = Limit(settings.VatPercent, numVat);
        numRate.Value = Limit(settings.DefaultLaborRate, numRate);
    }

    // An imported file can hold a number that the input does not accept.
    private static decimal Limit(decimal value, NumericUpDown input) =>
        Math.Max(input.Minimum, Math.Min(input.Maximum, value));

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        var settings = new WorkshopSettings
        {
            WorkshopName = txtName.Text,
            VatPercent = numVat.Value,
            DefaultLaborRate = numRate.Value
        };
        if (await Ui.RunAsync(() => _services.Settings.SaveAsync(settings)))
            MessageBox.Show(this, "The settings are saved.", "GarageBook");
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        string? path = Ui.AskSavePath(this, JsonFilter, $"garagebook-backup-{DateTime.Now:yyyy-MM-dd}.json");
        if (path != null && await Ui.RunAsync(() => _services.Settings.ExportAsync(path)))
            MessageBox.Show(this, "The backup is saved.", "GarageBook");
    }

    private async void btnImport_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = JsonFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK || !ConfirmReplace())
            return;

        string path = dialog.FileName;
        if (await Ui.RunAsync(() => _services.Settings.ImportAsync(path)))
            MessageBox.Show(this, "The backup is loaded.", "GarageBook");
    }

    private async void btnSample_Click(object? sender, EventArgs e)
    {
        if (ConfirmReplace())
            await Ui.RunAsync(() => _services.Settings.LoadSampleAsync());
    }

    private bool ConfirmReplace() =>
        _services.Workshop.Data.IsEmpty || Ui.Confirm(this, "This replaces all current data. Continue?");
}
