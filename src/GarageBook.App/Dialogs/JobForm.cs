using System.ComponentModel;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;

namespace GarageBook.App.Dialogs;

public partial class JobForm : Form
{
    private readonly AppServices _services;
    private readonly int _id;
    private readonly BindingList<JobPart> _parts;
    private readonly Dictionary<string, Control> _inputs;

    /// <summary>Opens the dialog for a new job (null) or an existing one.</summary>
    public static void Open(IWin32Window owner, AppServices services, RepairJob? job)
    {
        if (services.Workshop.Data.Vehicles.Count == 0)
        {
            MessageBox.Show(owner, "Add a vehicle first. Every job needs a vehicle.", "GarageBook");
            return;
        }

        using var form = new JobForm(services, job);
        form.ShowDialog(owner);
    }

    private JobForm(AppServices services, RepairJob? job)
    {
        InitializeComponent();
        _services = services;
        Theme.SetUpPrimaryButton(btnSave);
        _id = job?.Id ?? 0;
        _inputs = new Dictionary<string, Control>
        {
            [nameof(RepairJob.VehicleId)] = cmbVehicle,
            [nameof(RepairJob.Description)] = txtDescription,
            [nameof(RepairJob.DueOn)] = dtpDue,
            [nameof(RepairJob.LaborHours)] = numHours
        };

        var vehicles = services.Vehicles.Search();
        cmbVehicle.DisplayMember = nameof(Vehicle.DisplayName);
        foreach (var vehicle in vehicles)
            cmbVehicle.Items.Add(vehicle);

        GridHelper.SetUp(gridParts);
        GridHelper.AddColumn(gridParts, "Part", nameof(JobPart.Name), 200);
        GridHelper.AddColumn(gridParts, "Quantity", nameof(JobPart.Quantity), 70, "N0");
        GridHelper.AddColumn(gridParts, "Unit price", nameof(JobPart.UnitPrice), 90, "N2");
        GridHelper.AddColumn(gridParts, "Total", nameof(JobPart.Total), 90, "N2");

        // Copies, so Cancel really cancels and the saved job stays the same.
        _parts = new BindingList<JobPart>((job?.Parts ?? new List<JobPart>())
            .Select(p => new JobPart { Name = p.Name, Quantity = p.Quantity, UnitPrice = p.UnitPrice })
            .ToList());
        gridParts.DataSource = _parts;
        _parts.ListChanged += (_, _) => UpdateTotal();

        Text = job == null ? "New repair job" : "Edit repair job";
        numRate.Value = Math.Min(numRate.Maximum, job?.LaborRate ?? services.Settings.Current.DefaultLaborRate);
        dtpDue.Value = job?.DueOn ?? DateTime.Today.AddDays(1);
        if (job != null)
        {
            cmbVehicle.SelectedIndex = vehicles.FindIndex(v => v.Id == job.VehicleId);
            txtDescription.Text = job.Description;
            numHours.Value = Math.Min(numHours.Maximum, job.LaborHours);
            LockIfInvoiced();
        }
        UpdateTotal();
    }

    private void LockIfInvoiced()
    {
        if (!_services.Jobs.HasInvoice(_id))
            return;

        Text = "Repair job (locked, it has an invoice)";
        foreach (Control control in Controls)
            control.Enabled = control == btnCancel || control == gridParts;
        btnCancel.Text = "Close";
    }

    private RepairJob ReadInput() => new()
    {
        Id = _id,
        VehicleId = (cmbVehicle.SelectedItem as Vehicle)?.Id ?? 0,
        Description = txtDescription.Text,
        DueOn = dtpDue.Value.Date,
        LaborHours = numHours.Value,
        LaborRate = numRate.Value,
        Parts = _parts.ToList()
    };

    private void Amount_Changed(object? sender, EventArgs e)
    {
        // The designer code also raises this event, before the list exists.
        if (_parts != null)
            UpdateTotal();
    }

    private void UpdateTotal() => lblTotal.Text = $"Total without VAT: {ReadInput().Subtotal:N2} MKD";

    private void btnAddPart_Click(object? sender, EventArgs e)
    {
        errorProvider.SetError(txtPart, "");
        if (txtPart.Text.Trim() == "")
        {
            errorProvider.SetError(txtPart, "Enter the part name.");
            return;
        }

        _parts.Add(new JobPart { Name = txtPart.Text.Trim(), Quantity = (int)numQuantity.Value, UnitPrice = numPrice.Value });
        txtPart.Clear();
        numQuantity.Value = 1;
        numPrice.Value = 0;
        txtPart.Focus();
    }

    private void btnRemovePart_Click(object? sender, EventArgs e)
    {
        if (gridParts.CurrentRow?.DataBoundItem is JobPart part)
            _parts.Remove(part);
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        // A typed part that was not added would disappear without a word.
        if (txtPart.Text.Trim() != "" && !Ui.Confirm(this, "The part you typed is not added yet. Save the job without it?"))
            return;

        var input = ReadInput();
        await Ui.SaveDialogAsync(this, btnSave, errorProvider, _inputs, () => _services.Jobs.SaveAsync(input));
    }
}
