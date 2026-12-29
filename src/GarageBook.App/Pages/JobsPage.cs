using GarageBook.App.Dialogs;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;
using GarageBook.Core.Services;

namespace GarageBook.App.Pages;

public partial class JobsPage : UserControl, IPage
{
    private readonly AppServices _services;

    public JobsPage(AppServices services)
    {
        InitializeComponent();
        _services = services;

        GridHelper.SetUp(grid);
        GridHelper.AddColumn(grid, "Plate", nameof(JobRow.Plate), 90);
        GridHelper.AddColumn(grid, "Car", nameof(JobRow.Car), 120);
        GridHelper.AddColumn(grid, "Work", nameof(JobRow.Work), 190);
        GridHelper.AddColumn(grid, "Status", nameof(JobRow.Status), 85);
        GridHelper.AddColumn(grid, "Due", nameof(JobRow.Due), 85, "dd.MM.yyyy");
        GridHelper.AddColumn(grid, "Total without VAT", nameof(JobRow.Total), 110, "N2");
        GridHelper.AddColumn(grid, "Invoice", nameof(JobRow.Invoice), 75);

        // Index 0 means all. The other items follow the order of the JobStatus enum.
        cmbStatus.Items.Add("All");
        foreach (JobStatus status in Enum.GetValues(typeof(JobStatus)))
            cmbStatus.Items.Add(status.ToText());
        cmbStatus.SelectedIndex = 0;
    }

    public void RefreshPage()
    {
        var filter = new JobFilter
        {
            Text = txtSearch.Text,
            Status = cmbStatus.SelectedIndex > 0 ? (JobStatus)(cmbStatus.SelectedIndex - 1) : null,
            OnlyOverdue = chkOverdue.Checked
        };
        var invoiceNumbers = _services.Workshop.Data.Invoices.ToDictionary(i => i.JobId, i => i.Number);

        GridHelper.Show(grid, _services.Jobs.Search(filter).Select(j =>
        {
            var vehicle = _services.Jobs.VehicleOf(j);
            return new JobRow
            {
                Id = j.Id,
                Plate = vehicle?.Plate ?? "",
                Car = $"{vehicle?.Make} {vehicle?.Model}",
                Work = j.Description,
                Status = j.Status.ToText(),
                Due = j.DueOn,
                Total = j.Subtotal,
                Invoice = invoiceNumbers.TryGetValue(j.Id, out var number) ? number : "",
                IsOverdue = j.IsOverdue(DateTime.Today)
            };
        }));
    }

    private RepairJob? SelectedJob => _services.Jobs.Find(GridHelper.SelectedId(grid));

    private void Filter_Changed(object? sender, EventArgs e)
    {
        // The constructor also raises this event, before the services exist.
        if (_services != null)
            RefreshPage();
    }

    private void btnNew_Click(object? sender, EventArgs e) => JobForm.Open(this, _services, null);

    private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditSelected();
    }

    private void EditSelected()
    {
        if (SelectedJob is { } job)
            JobForm.Open(this, _services, job);
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedJob is { } job && Ui.Confirm(this, $"Delete the job \"{job.Description}\"?"))
            await Ui.RunAsync(() => _services.Jobs.DeleteAsync(job.Id));
    }

    private async void btnNext_Click(object? sender, EventArgs e)
    {
        if (SelectedJob is { } job)
            await Ui.RunAsync(() => _services.Jobs.MoveAsync(job.Id, job.Status + 1));
    }

    private async void btnInvoice_Click(object? sender, EventArgs e)
    {
        if (SelectedJob is { } job)
            await Ui.RunAsync(() => _services.Invoices.IssueAsync(job.Id));
    }

    private void grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && e.CellStyle != null && grid.Rows[e.RowIndex].DataBoundItem is JobRow { IsOverdue: true })
        {
            e.CellStyle.ForeColor = Theme.Warning;
            e.CellStyle.SelectionForeColor = Theme.Warning;
        }
    }
}
