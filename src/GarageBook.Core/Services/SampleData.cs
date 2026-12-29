using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

/// <summary>Invented data for trying the program and for the presentation.</summary>
public static class SampleData
{
    public static WorkshopData Create(DateTime today)
    {
        var data = new WorkshopData();

        var arben = AddCustomer(data, "Arben Example", "070 000 101", "arben@example.com");
        var elena = AddCustomer(data, "Elena Sample", "070 000 102", "elena@example.com");
        var marko = AddCustomer(data, "Marko Test", "070 000 103", "");
        var selin = AddCustomer(data, "Selin Demo", "070 000 104", "selin@example.com");
        var taxi = AddCustomer(data, "Demo Taxi Company", "02 000 0105", "office@example.com");

        var astra = AddVehicle(data, arben, "SK 1001 AA", "Opel", "Astra", 2014, 168000);
        var golf = AddVehicle(data, elena, "SK 1002 AB", "Volkswagen", "Golf", 2017, 121500);
        var clio = AddVehicle(data, marko, "TE 1003 AC", "Renault", "Clio", 2012, 203400);
        var yaris = AddVehicle(data, selin, "SK 1004 AD", "Toyota", "Yaris", 2020, 48200);
        var octavia = AddVehicle(data, taxi, "SK 1005 AE", "Skoda", "Octavia", 2019, 287000);
        var superb = AddVehicle(data, taxi, "SK 1006 AF", "Skoda", "Superb", 2021, 194000);

        // Finished work from the past months gives the charts something to show.
        AddDelivered(data, clio, "Timing belt replacement", today.AddMonths(-14), 5m, true, Part("Timing belt kit", 1, 6200));
        AddDelivered(data, octavia, "Oil change and filters", today.AddMonths(-5), 1m, true, Part("Engine oil 5W-30 (1 l)", 5, 480), Part("Oil filter", 1, 450));
        AddDelivered(data, astra, "Front brake pads", today.AddMonths(-4), 1.5m, true, Part("Brake pad set", 1, 2400));
        AddDelivered(data, superb, "Clutch replacement", today.AddMonths(-3), 6m, true, Part("Clutch kit", 1, 14500));
        AddDelivered(data, golf, "Suspension repair", today.AddMonths(-2), 3m, true, Part("Shock absorber", 2, 3900));
        AddDelivered(data, octavia, "Brake discs and pads", today.AddMonths(-1), 2.5m, true, Part("Brake disc", 2, 2700), Part("Brake pad set", 1, 2400));
        AddDelivered(data, yaris, "Oil change and filters", today.AddDays(-9), 1m, false, Part("Engine oil 5W-30 (1 l)", 4, 480), Part("Oil filter", 1, 450));

        // Current work, one or more in every column of the board.
        AddJob(data, yaris, "Check engine light", JobStatus.Waiting, today.AddDays(-1), today.AddDays(2), 1m);
        AddJob(data, astra, "Air conditioning refill", JobStatus.Waiting, today, today.AddDays(4), 1m, Part("Refrigerant (100 g)", 5, 220));
        AddJob(data, golf, "Exhaust replacement", JobStatus.InProgress, today.AddDays(-6), today.AddDays(-2), 2m, Part("Rear muffler", 1, 5300));
        AddJob(data, superb, "Front wheel bearing", JobStatus.InProgress, today.AddDays(-1), today.AddDays(1), 2.5m, Part("Wheel bearing", 1, 2950));
        AddJob(data, octavia, "Battery replacement", JobStatus.Ready, today.AddDays(-2), today, 0.5m, Part("Battery 70 Ah", 1, 5600));

        return data;
    }

    private static JobPart Part(string name, int quantity, decimal price) =>
        new() { Name = name, Quantity = quantity, UnitPrice = price };

    private static Customer AddCustomer(WorkshopData data, string name, string phone, string email)
    {
        var customer = new Customer { Id = data.NextId(), FullName = name, Phone = phone, Email = email };
        data.Customers.Add(customer);
        return customer;
    }

    private static Vehicle AddVehicle(WorkshopData data, Customer owner, string plate, string make, string model, int year, int mileage)
    {
        var vehicle = new Vehicle
        {
            Id = data.NextId(), CustomerId = owner.Id, Plate = plate,
            Make = make, Model = model, Year = year, Mileage = mileage
        };
        data.Vehicles.Add(vehicle);
        return vehicle;
    }

    private static RepairJob AddJob(WorkshopData data, Vehicle vehicle, string description, JobStatus status,
        DateTime createdOn, DateTime dueOn, decimal hours, params JobPart[] parts)
    {
        var job = new RepairJob
        {
            Id = data.NextId(), VehicleId = vehicle.Id, Description = description, Status = status,
            CreatedOn = createdOn, DueOn = dueOn.Date, LaborHours = hours,
            LaborRate = data.Settings.DefaultLaborRate, Parts = parts.ToList()
        };
        data.Jobs.Add(job);
        return job;
    }

    private static void AddDelivered(WorkshopData data, Vehicle vehicle, string description,
        DateTime createdOn, decimal hours, bool isPaid, params JobPart[] parts)
    {
        var finishedOn = createdOn.AddDays(2);
        var job = AddJob(data, vehicle, description, JobStatus.Delivered, createdOn, finishedOn, hours, parts);
        job.DeliveredOn = finishedOn;

        var invoice = InvoiceService.CreateInvoice(data, job, finishedOn);
        invoice.PaidOn = isPaid ? finishedOn : null;
        data.Invoices.Add(invoice);
    }
}
