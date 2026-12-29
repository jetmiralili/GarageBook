using GarageBook.App.Helpers;
using GarageBook.Core.Models;
using GarageBook.Core.Services;

namespace GarageBook.App.Dialogs;

public partial class CustomerForm : Form
{
    private readonly CustomerService _customers;
    private readonly int _id;
    private readonly Dictionary<string, Control> _inputs;

    /// <param name="customer">The customer to edit, or null for a new one.</param>
    public CustomerForm(CustomerService customers, Customer? customer)
    {
        InitializeComponent();
        _customers = customers;
        _id = customer?.Id ?? 0;
        _inputs = new Dictionary<string, Control>
        {
            [nameof(Customer.FullName)] = txtName,
            [nameof(Customer.Phone)] = txtPhone,
            [nameof(Customer.Email)] = txtEmail
        };

        Text = customer == null ? "New customer" : "Edit customer";
        txtName.Text = customer?.FullName;
        txtPhone.Text = customer?.Phone;
        txtEmail.Text = customer?.Email;
        txtNotes.Text = customer?.Notes;
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        var input = new Customer
        {
            Id = _id,
            FullName = txtName.Text,
            Phone = txtPhone.Text,
            Email = txtEmail.Text,
            Notes = txtNotes.Text
        };
        await Ui.SaveDialogAsync(this, btnSave, errorProvider, _inputs, () => _customers.SaveAsync(input));
    }
}
