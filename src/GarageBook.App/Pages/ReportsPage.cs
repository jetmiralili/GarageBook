using GarageBook.App.Helpers;
using GarageBook.Core;
using GarageBook.Core.Services;

namespace GarageBook.App.Pages;

public partial class ReportsPage : UserControl, IPage
{
    private readonly AppServices _services;
    private ReportTable? _report;

    public ReportsPage(AppServices services)
    {
        InitializeComponent();
        GridHelper.SetUp(grid);
        Theme.SetUpPrimaryButton(btnCsv);

        // The items follow the order of the ReportKind enum.
        cmbKind.Items.AddRange(new object[] { "Invoiced by month", "Invoiced by customer", "Parts used", "Jobs by car make" });
        cmbKind.SelectedIndex = 0;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-11);
        _services = services;
    }

    public void RefreshPage()
    {
        try
        {
            _report = _services.Reports.Create((ReportKind)cmbKind.SelectedIndex, dtpFrom.Value, dtpTo.Value);
            lblReport.Text = _report.Title;
            lblReport.ForeColor = Theme.Text;
        }
        catch (RuleException ex)
        {
            // Shown on the page, because a message box would interrupt the user between two dates.
            _report = null;
            lblReport.Text = ex.Message;
            lblReport.ForeColor = Theme.Warning;
        }

        btnCsv.Enabled = _report is { Rows.Count: > 0 };
        chart.ShowPoints(_report?.Chart ?? new List<ChartPoint>());
        ShowRows(_report);
    }

    private void ShowRows(ReportTable? report)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        if (report == null)
            return;

        for (int i = 0; i < report.Columns.Length; i++)
        {
            bool isMoney = report.Rows.Count > 0 && report.Rows[0][i] is decimal;
            GridHelper.AddColumn(grid, report.Columns[i], "", i == 0 ? 200 : 100, isMoney ? "N2" : "");
        }
        foreach (var row in report.Rows)
            grid.Rows.Add(row);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        // The constructor also raises this event, before the services exist.
        if (_services != null)
            RefreshPage();
    }

    private async void btnCsv_Click(object? sender, EventArgs e)
    {
        if (_report is not { } report)
            return;

        string? path = Ui.AskSavePath(this, "CSV file (*.csv)|*.csv", report.Title + ".csv");
        if (path != null && await Ui.RunAsync(() => CsvWriter.WriteAsync(report, path)))
            MessageBox.Show(this, "The report is saved.", "GarageBook");
    }
}
