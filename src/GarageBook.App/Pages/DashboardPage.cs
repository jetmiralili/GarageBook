using GarageBook.App.Helpers;
using GarageBook.Core.Models;
using GarageBook.Core.Services;

namespace GarageBook.App.Pages;

public partial class DashboardPage : UserControl, IPage
{
    private readonly AppServices _services;

    public DashboardPage(AppServices services)
    {
        InitializeComponent();
        _services = services;

        GridHelper.SetUp(gridNext);
        GridHelper.AddColumn(gridNext, "Plate", nameof(JobRow.Plate), 100);
        GridHelper.AddColumn(gridNext, "Work", nameof(JobRow.Work), 190);
        GridHelper.AddColumn(gridNext, "Status", nameof(JobRow.Status), 90);
        GridHelper.AddColumn(gridNext, "Due", nameof(JobRow.Due), 90, "dd.MM.yyyy");

        GridHelper.SetUp(gridService);
        GridHelper.AddColumn(gridService, "Plate", nameof(VehicleRow.Plate), 100);
        GridHelper.AddColumn(gridService, "Owner", nameof(VehicleRow.Owner), 120);
        GridHelper.AddColumn(gridService, "Last service", nameof(VehicleRow.LastService), 100, "dd.MM.yyyy");
    }

    public void RefreshPage()
    {
        var summary = _services.Reports.GetSummary();
        lblOpen.Text = summary.OpenJobs.ToString();
        lblOverdue.Text = summary.OverdueJobs.ToString();
        lblOverdue.ForeColor = summary.OverdueJobs > 0 ? Theme.Warning : Theme.Text;
        lblMonth.Text = summary.InvoicedThisMonth.ToString("N0");
        lblUnpaid.Text = summary.UnpaidTotal.ToString("N0");

        chart.ShowPoints(_services.Reports.LastSixMonths());

        var openJobs = _services.Jobs.Search(new JobFilter()).Where(j => j.IsOpen);
        GridHelper.Show(gridNext, openJobs.Select(j => new JobRow
        {
            Id = j.Id,
            Plate = _services.Jobs.VehicleOf(j)?.Plate ?? "",
            Work = j.Description,
            Status = j.Status.ToText(),
            Due = j.DueOn
        }));

        GridHelper.Show(gridService, _services.Vehicles.Search(onlyServiceDue: true).Select(v => new VehicleRow
        {
            Id = v.Id,
            Plate = v.Plate,
            Owner = _services.Vehicles.OwnerName(v),
            LastService = _services.Vehicles.LastServiceOn(v)
        }));
    }
}
