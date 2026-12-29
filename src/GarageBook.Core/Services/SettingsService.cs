using GarageBook.Core.Models;
using GarageBook.Core.Storage;

namespace GarageBook.Core.Services;

/// <summary>Workshop settings, backup, restore and sample data.</summary>
public class SettingsService
{
    private readonly Workshop _workshop;

    public SettingsService(Workshop workshop)
    {
        _workshop = workshop;
    }

    public WorkshopSettings Current => _workshop.Data.Settings;

    public Task SaveAsync(WorkshopSettings input)
    {
        var checker = new FieldChecker();
        checker.Check(input.WorkshopName.Trim() != "", nameof(input.WorkshopName), "Enter the workshop name.");
        checker.Check(input.VatPercent >= 0 && input.VatPercent <= 100, nameof(input.VatPercent), "VAT must be between 0 and 100.");
        checker.Check(input.DefaultLaborRate >= 0, nameof(input.DefaultLaborRate), "The hourly rate cannot be negative.");
        checker.ThrowIfAny();

        return _workshop.ChangeAsync(data =>
        {
            data.Settings.WorkshopName = input.WorkshopName.Trim();
            data.Settings.VatPercent = input.VatPercent;
            data.Settings.DefaultLaborRate = input.DefaultLaborRate;
        });
    }

    public async Task ExportAsync(string path)
    {
        using var writer = new StreamWriter(path, false);
        await writer.WriteAsync(WorkshopJson.ToJson(_workshop.Data));
    }

    /// <summary>Reads and checks the whole file before it replaces anything.</summary>
    public async Task ImportAsync(string path)
    {
        string json;
        using (var reader = new StreamReader(path))
            json = await reader.ReadToEndAsync();
        await _workshop.ReplaceAsync(WorkshopJson.FromJson(json));
    }

    public Task LoadSampleAsync() => _workshop.ReplaceAsync(SampleData.Create(DateTime.Now));
}
