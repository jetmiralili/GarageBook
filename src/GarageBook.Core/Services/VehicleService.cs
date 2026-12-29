using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

public class VehicleService
{
    public const int ServiceIntervalMonths = 12;

    private readonly Workshop _workshop;
    private readonly Func<DateTime> _now;

    public VehicleService(Workshop workshop, Func<DateTime>? now = null)
    {
        _workshop = workshop;
        _now = now ?? (() => DateTime.Now);
    }

    public List<Vehicle> Search(string text = "", bool onlyServiceDue = false)
    {
        return _workshop.Data.Vehicles
            .Where(v => TextSearch.Matches(text, v.Plate, Vehicle.NormalizePlate(v.Plate), v.Make, v.Model, OwnerName(v)))
            .Where(v => !onlyServiceDue || IsServiceDue(v))
            .OrderBy(v => v.Plate)
            .ToList();
    }

    public Vehicle? Find(int id) => _workshop.Data.Vehicles.FirstOrDefault(v => v.Id == id);

    public string OwnerName(Vehicle vehicle) =>
        _workshop.Data.Customers.FirstOrDefault(c => c.Id == vehicle.CustomerId)?.FullName ?? "";

    public DateTime? LastServiceOn(Vehicle vehicle) =>
        _workshop.Data.Jobs.Where(j => j.VehicleId == vehicle.Id).Max(j => j.DeliveredOn);

    /// <summary>
    /// A car is due when its last delivered job is 12 or more months old
    /// and it is not already in the workshop.
    /// </summary>
    public bool IsServiceDue(Vehicle vehicle)
    {
        bool isInWorkshop = _workshop.Data.Jobs.Any(j => j.VehicleId == vehicle.Id && j.IsOpen);
        var last = LastServiceOn(vehicle);
        return !isInWorkshop && last.HasValue
            && last.Value.Date.AddMonths(ServiceIntervalMonths) <= _now().Date;
    }

    public Task SaveAsync(Vehicle input)
    {
        Validate(input);

        return _workshop.ChangeAsync(data =>
        {
            string plate = Vehicle.NormalizePlate(input.Plate);
            if (data.Vehicles.Any(v => v.Id != input.Id && Vehicle.NormalizePlate(v.Plate) == plate))
                throw new RuleException(new Dictionary<string, string>
                {
                    [nameof(Vehicle.Plate)] = "Another vehicle already has this plate."
                });
            if (data.Customers.All(c => c.Id != input.CustomerId))
                throw new RuleException("This customer no longer exists.");

            var vehicle = data.Vehicles.FirstOrDefault(v => v.Id == input.Id);
            if (vehicle == null)
            {
                if (input.Id != 0)
                    throw new RuleException("This vehicle no longer exists.");
                vehicle = new Vehicle { Id = data.NextId() };
                data.Vehicles.Add(vehicle);
            }

            vehicle.CustomerId = input.CustomerId;
            vehicle.Plate = input.Plate.Trim().ToUpperInvariant();
            vehicle.Make = input.Make.Trim();
            vehicle.Model = input.Model.Trim();
            vehicle.Year = input.Year;
            vehicle.Mileage = input.Mileage;
        });
    }

    public Task DeleteAsync(int id)
    {
        return _workshop.ChangeAsync(data =>
        {
            if (data.Jobs.Any(j => j.VehicleId == id))
                throw new RuleException("This vehicle has repair jobs, so its history must stay.");
            data.Vehicles.RemoveAll(v => v.Id == id);
        });
    }

    private void Validate(Vehicle input)
    {
        int maxYear = _now().Year + 1;
        var checker = new FieldChecker();
        checker.Check(input.CustomerId > 0, nameof(Vehicle.CustomerId), "Choose the owner.");
        checker.Check(Vehicle.NormalizePlate(input.Plate).Length >= 4, nameof(Vehicle.Plate),
            "Enter a plate with at least 4 letters or digits.");
        checker.Check(input.Make.Trim() != "", nameof(Vehicle.Make), "Enter the make, for example Opel.");
        checker.Check(input.Model.Trim() != "", nameof(Vehicle.Model), "Enter the model, for example Astra.");
        checker.Check(input.Year >= 1950 && input.Year <= maxYear, nameof(Vehicle.Year),
            $"The year must be between 1950 and {maxYear}.");
        checker.Check(input.Mileage >= 0, nameof(Vehicle.Mileage), "Mileage cannot be negative.");
        checker.ThrowIfAny();
    }
}
