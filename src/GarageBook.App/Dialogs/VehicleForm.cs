using GarageBook.App.Helpers;
using GarageBook.Core.Models;

namespace GarageBook.App.Dialogs;

public partial class VehicleForm : Form
{
    private readonly AppServices _services;
    private readonly int _id;
    private readonly Dictionary<string, Control> _inputs;

    /// <param name="vehicle">The vehicle to edit, or null for a new one.</param>
    public VehicleForm(AppServices services, Vehicle? vehicle)
    {
        InitializeComponent();
        _services = services;
        _id = vehicle?.Id ?? 0;
        _inputs = new Dictionary<string, Control>
        {
            [nameof(Vehicle.CustomerId)] = cmbOwner,
            [nameof(Vehicle.Plate)] = txtPlate,
            [nameof(Vehicle.Make)] = txtMake,
            [nameof(Vehicle.Model)] = txtModel,
            [nameof(Vehicle.Year)] = numYear,
            [nameof(Vehicle.Mileage)] = numMileage
        };

        var owners = services.Customers.Search();
        cmbOwner.DisplayMember = nameof(Customer.FullName);
        foreach (var owner in owners)
            cmbOwner.Items.Add(owner);

        Text = vehicle == null ? "New vehicle" : "Edit vehicle";
        if (vehicle != null)
        {
            cmbOwner.SelectedIndex = owners.FindIndex(c => c.Id == vehicle.CustomerId);
            txtPlate.Text = vehicle.Plate;
            txtMake.Text = vehicle.Make;
            txtModel.Text = vehicle.Model;
            numYear.Value = Math.Max(numYear.Minimum, Math.Min(numYear.Maximum, vehicle.Year));
            numMileage.Value = Math.Max(0, Math.Min(numMileage.Maximum, vehicle.Mileage));
        }
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        var input = new Vehicle
        {
            Id = _id,
            CustomerId = (cmbOwner.SelectedItem as Customer)?.Id ?? 0,
            Plate = txtPlate.Text,
            Make = txtMake.Text,
            Model = txtModel.Text,
            Year = (int)numYear.Value,
            Mileage = (int)numMileage.Value
        };
        await Ui.SaveDialogAsync(this, btnSave, errorProvider, _inputs, () => _services.Vehicles.SaveAsync(input));
    }
}
