using GarageBook.App.Helpers;
using GarageBook.App.Pages;

namespace GarageBook.App;

public partial class MainForm : Form
{
    private readonly AppServices _services;
    private readonly Dictionary<Button, UserControl> _pages;
    private Button? _activeButton;

    public MainForm(AppServices services)
    {
        InitializeComponent();
        _services = services;
        _pages = new Dictionary<Button, UserControl>
        {
            [btnDashboard] = new DashboardPage(services),
            [btnBoard] = new BoardPage(services),
            [btnJobs] = new JobsPage(services),
            [btnCustomers] = new CustomersPage(services),
            [btnVehicles] = new VehiclesPage(services),
            [btnInvoices] = new InvoicesPage(services),
            [btnReports] = new ReportsPage(services),
            [btnSettings] = new SettingsPage(services),
            [btnHelp] = new HelpPage()
        };
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        pnlNav.Enabled = false;
        try
        {
            string? warning = await _services.Workshop.LoadAsync();
            if (warning != null)
                MessageBox.Show(this, warning, "GarageBook", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (_services.Workshop.Data.IsEmpty && Ui.Confirm(this, "There is no data yet. Load sample data to try the program?"))
                await _services.Settings.LoadSampleAsync();
        }
        catch (Exception ex)
        {
            // Without a clean load, the next save could overwrite good data.
            MessageBox.Show(this, "The data could not be opened, so the program will close.\n\n" + ex.Message,
                "GarageBook", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        _services.Workshop.Changed += Workshop_Changed;
        pnlNav.Enabled = true;
        ShowPage(btnDashboard);
    }

    private void NavButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button button)
            ShowPage(button);
    }

    private void ShowPage(Button button)
    {
        if (_activeButton != null)
            _activeButton.BackColor = Theme.Navigation;
        _activeButton = button;
        button.BackColor = Theme.Accent;

        var page = _pages[button];
        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();
        page.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(page);
        pnlContent.ResumeLayout();
        RefreshActivePage();
    }

    private void RefreshActivePage()
    {
        if (_activeButton != null && _pages[_activeButton] is IPage page)
            page.RefreshPage();
    }

    private void Workshop_Changed(object? sender, EventArgs e)
    {
        lblStatus.Text = $"Saved at {DateTime.Now:HH:mm:ss}";
        RefreshActivePage();
    }

    private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_services.Workshop.IsSaving)
            return;

        e.Cancel = true;
        await _services.Workshop.WaitForSaveAsync();
        Close();
    }
}
