using GarageBook.App.Dialogs;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;

namespace GarageBook.App.Pages;

public partial class VehiclesPage : UserControl, IPage
{
    private readonly AppServices _services;

    public VehiclesPage(AppServices services)
    {
        InitializeComponent();
        _services = services;

        GridHelper.SetUp(grid);
        GridHelper.AddColumn(grid, "Plate", nameof(VehicleRow.Plate), 100);
        GridHelper.AddColumn(grid, "Car", nameof(VehicleRow.Car), 150);
        GridHelper.AddColumn(grid, "Year", nameof(VehicleRow.Year), 60);
        GridHelper.AddColumn(grid, "Owner", nameof(VehicleRow.Owner), 150);
        GridHelper.AddColumn(grid, "Mileage (km)", nameof(VehicleRow.Mileage), 95, "N0");
        GridHelper.AddColumn(grid, "Last service", nameof(VehicleRow.LastService), 95, "dd.MM.yyyy");
        GridHelper.AddColumn(grid, "Reminder", nameof(VehicleRow.Service), 95);
    }

    public void RefreshPage()
    {
        var service = _services.Vehicles;
        GridHelper.Show(grid, service.Search(txtSearch.Text, chkServiceDue.Checked).Select(v => new VehicleRow
        {
            Id = v.Id,
            Plate = v.Plate,
            Car = $"{v.Make} {v.Model}",
            Year = v.Year,
            Owner = service.OwnerName(v),
            Mileage = v.Mileage,
            LastService = service.LastServiceOn(v),
            Service = service.IsServiceDue(v) ? "Service due" : ""
        }));
    }

    private Vehicle? SelectedVehicle => _services.Vehicles.Find(GridHelper.SelectedId(grid));

    private void Filter_Changed(object? sender, EventArgs e) => RefreshPage();

    private void btnNew_Click(object? sender, EventArgs e) => OpenForm(null);

    private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditSelected();
    }

    private void EditSelected()
    {
        if (SelectedVehicle is { } vehicle)
            OpenForm(vehicle);
    }

    private void OpenForm(Vehicle? vehicle)
    {
        if (_services.Workshop.Data.Customers.Count == 0)
        {
            MessageBox.Show(this, "Add a customer first. Every vehicle needs an owner.", "GarageBook");
            return;
        }

        using var form = new VehicleForm(_services, vehicle);
        form.ShowDialog(this);
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedVehicle is { } vehicle && Ui.Confirm(this, $"Delete {vehicle.DisplayName}?"))
            await Ui.RunAsync(() => _services.Vehicles.DeleteAsync(vehicle.Id));
    }
}
