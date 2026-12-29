using System.Text.Json;
using System.Text.Json.Serialization;
using GarageBook.Core.Models;

namespace GarageBook.Core.Storage;

/// <summary>Converts the data to JSON and back, and checks that the content makes sense.</summary>
public static class WorkshopJson
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    public static string ToJson(WorkshopData data) => JsonSerializer.Serialize(data, Options);

    public static WorkshopData FromJson(string json)
    {
        WorkshopData? data;
        try
        {
            data = JsonSerializer.Deserialize<WorkshopData>(json, Options);
        }
        catch (JsonException)
        {
            throw new RuleException("The file is not a valid GarageBook file.");
        }

        if (data == null)
            throw new RuleException("The file is empty.");

        CheckContent(data);
        return data;
    }

    public static WorkshopData Clone(WorkshopData data) => FromJson(ToJson(data));

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions { WriteIndented = true, IgnoreReadOnlyProperties = true };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    private static void CheckContent(WorkshopData data)
    {
        if (data.Settings?.WorkshopName == null
            || data.Customers == null || data.Vehicles == null || data.Jobs == null || data.Invoices == null
            || data.Customers.Any(c => HasNull(c?.FullName, c?.Phone, c?.Email, c?.Notes))
            || data.Vehicles.Any(v => HasNull(v?.Plate, v?.Make, v?.Model))
            || data.Jobs.Any(j => HasNull(j?.Description, j?.Parts) || j!.Parts.Any(p => HasNull(p?.Name)))
            || data.Invoices.Any(i => HasNull(i?.Number, i?.CustomerName, i?.VehicleText, i?.Lines)
                || i!.Lines.Any(l => HasNull(l?.Text))))
        {
            throw new RuleException("The file is damaged: some parts are missing.");
        }

        var ids = data.Customers.Select(c => c.Id)
            .Concat(data.Vehicles.Select(v => v.Id))
            .Concat(data.Jobs.Select(j => j.Id))
            .Concat(data.Invoices.Select(i => i.Id))
            .ToList();
        if (ids.Distinct().Count() != ids.Count)
            throw new RuleException("The file is damaged: two records have the same ID.");

        var customers = new HashSet<int>(data.Customers.Select(c => c.Id));
        var vehicles = new HashSet<int>(data.Vehicles.Select(v => v.Id));
        var jobs = new HashSet<int>(data.Jobs.Select(j => j.Id));
        bool isBroken = data.Vehicles.Any(v => !customers.Contains(v.CustomerId))
            || data.Jobs.Any(j => !vehicles.Contains(j.VehicleId))
            || data.Invoices.Any(i => !jobs.Contains(i.JobId));
        if (isBroken)
            throw new RuleException("The file is damaged: a record points to something that does not exist.");

        data.LastId = Math.Max(data.LastId, ids.DefaultIfEmpty(0).Max());
    }

    private static bool HasNull(params object?[] values) => values.Any(v => v == null);
}
