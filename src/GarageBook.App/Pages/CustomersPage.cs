using GarageBook.App.Dialogs;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;

namespace GarageBook.App.Pages;

public partial class CustomersPage : UserControl, IPage
{
    private readonly AppServices _services;

    public CustomersPage(AppServices services)
    {
        InitializeComponent();
        _services = services;

        GridHelper.SetUp(grid);
        GridHelper.AddColumn(grid, "Name", nameof(CustomerRow.Name), 160);
        GridHelper.AddColumn(grid, "Phone", nameof(CustomerRow.Phone), 110);
        GridHelper.AddColumn(grid, "Email", nameof(CustomerRow.Email), 160);
        GridHelper.AddColumn(grid, "Vehicles", nameof(CustomerRow.Vehicles), 70, "N0");
        GridHelper.AddColumn(grid, "Notes", nameof(CustomerRow.Notes), 200);
    }

    public void RefreshPage()
    {
        var vehicles = _services.Workshop.Data.Vehicles;
        GridHelper.Show(grid, _services.Customers.Search(txtSearch.Text).Select(c => new CustomerRow
        {
            Id = c.Id,
            Name = c.FullName,
            Phone = c.Phone,
            Email = c.Email,
            Vehicles = vehicles.Count(v => v.CustomerId == c.Id),
            Notes = c.Notes
        }));
    }

    private Customer? SelectedCustomer => _services.Customers.Find(GridHelper.SelectedId(grid));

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
        if (SelectedCustomer is { } customer)
            OpenForm(customer);
    }

    private void OpenForm(Customer? customer)
    {
        using var form = new CustomerForm(_services.Customers, customer);
        form.ShowDialog(this);
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedCustomer is { } customer && Ui.Confirm(this, $"Delete {customer.FullName}?"))
            await Ui.RunAsync(() => _services.Customers.DeleteAsync(customer.Id));
    }
}
