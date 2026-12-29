using System.Diagnostics;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;
using GarageBook.Core.Services;

namespace GarageBook.App.Pages;

public partial class InvoicesPage : UserControl, IPage
{
    private readonly AppServices _services;

    public InvoicesPage(AppServices services)
    {
        InitializeComponent();
        _services = services;
        Theme.SetUpPrimaryButton(btnPaid);

        GridHelper.SetUp(grid);
        GridHelper.AddColumn(grid, "Number", nameof(InvoiceRow.Number), 80);
        GridHelper.AddColumn(grid, "Date", nameof(InvoiceRow.Date), 85, "dd.MM.yyyy");
        GridHelper.AddColumn(grid, "Customer", nameof(InvoiceRow.Customer), 140);
        GridHelper.AddColumn(grid, "Vehicle", nameof(InvoiceRow.Vehicle), 190);
        GridHelper.AddColumn(grid, "Total with VAT", nameof(InvoiceRow.Total), 105, "N2");
        GridHelper.AddColumn(grid, "Status", nameof(InvoiceRow.Status), 120);

        GridHelper.SetUp(gridLines);
        GridHelper.AddColumn(gridLines, "Item", nameof(InvoiceLine.Text), 300);
        GridHelper.AddColumn(gridLines, "Quantity", nameof(InvoiceLine.Quantity), 80, "N2");
        GridHelper.AddColumn(gridLines, "Price", nameof(InvoiceLine.UnitPrice), 100, "N2");
        GridHelper.AddColumn(gridLines, "Total", nameof(InvoiceLine.Total), 100, "N2");
    }

    public void RefreshPage()
    {
        GridHelper.Show(grid, _services.Invoices.Search(txtSearch.Text, chkUnpaid.Checked).Select(i => new InvoiceRow
        {
            Id = i.Id,
            Number = i.Number,
            Date = i.IssuedOn,
            Customer = i.CustomerName,
            Vehicle = i.VehicleText,
            Total = i.Total,
            Status = i.IsPaid ? $"Paid {i.PaidOn:dd.MM.yyyy}" : "Not paid"
        }));
        ShowSelected();
    }

    private Invoice? SelectedInvoice => _services.Invoices.Find(GridHelper.SelectedId(grid));

    private void Filter_Changed(object? sender, EventArgs e) => RefreshPage();

    private void grid_SelectionChanged(object? sender, EventArgs e) => ShowSelected();

    private void ShowSelected()
    {
        var invoice = SelectedInvoice;
        btnPaid.Enabled = btnHtml.Enabled = btnCancelInvoice.Enabled = invoice != null;
        btnPaid.Text = invoice is { IsPaid: true } ? "Mark as unpaid" : "Mark as paid";
        lblLines.Text = invoice == null ? "Invoice lines"
            : $"Lines of {invoice.Number}: {invoice.Subtotal:N2} + VAT {invoice.VatAmount:N2} = {invoice.Total:N2} MKD";
        gridLines.DataSource = new SortableList<InvoiceLine>(invoice?.Lines ?? new List<InvoiceLine>());
    }

    private async void btnPaid_Click(object? sender, EventArgs e)
    {
        if (SelectedInvoice is { } invoice)
            await Ui.RunAsync(() => _services.Invoices.SetPaidAsync(invoice.Id, !invoice.IsPaid));
    }

    private async void btnCancelInvoice_Click(object? sender, EventArgs e)
    {
        if (SelectedInvoice is { } invoice && Ui.Confirm(this, $"Cancel invoice {invoice.Number}? It will be deleted."))
            await Ui.RunAsync(() => _services.Invoices.CancelAsync(invoice.Id));
    }

    private async void btnHtml_Click(object? sender, EventArgs e)
    {
        if (SelectedInvoice is not { } invoice)
            return;

        string? path = Ui.AskSavePath(this, "Web page (*.html)|*.html", $"Invoice {invoice.Number}.html");
        if (path == null)
            return;

        await Ui.RunAsync(async () =>
        {
            await InvoiceHtml.WriteAsync(invoice, _services.Settings.Current.WorkshopName, path);
            // The page opens in the browser, and the user prints it from there.
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        });
    }
}
