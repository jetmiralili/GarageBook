namespace GarageBook.App.Pages;

public partial class HelpPage : UserControl
{
    private static readonly string[] Members = { "Jetmir Alilov", "Kastriot Sejdiji" };

    private const string HelpText = @"NEW CAR IN THE WORKSHOP
1. Customers > New: add the owner.
2. Vehicles > New: add the car and choose the owner.
3. Repair jobs > New: describe the work, the due date, the labor hours and the parts.

FOLLOW THE WORK
Open Workshop board and drag the car to the next column. A job moves one step at a time:
Waiting > In progress > Ready > Delivered.
A job in red is late.

INVOICE AND DELIVERY
1. When the job is Ready, select it in Repair jobs and click Issue invoice.
2. In Invoices, click Save to print to open a page that you can print.
3. Click Mark as paid when the customer pays.
4. Move the job to Delivered. The program does not allow this without an invoice.

SERVICE REMINDERS
A car appears on the Dashboard 12 months after its last delivered job.

BACKUP
Settings and backup > Export backup saves everything in one JSON file.";

    public HelpPage()
    {
        InitializeComponent();
        txtHelp.Text = Normalize(HelpText);
        txtAbout.Text = Normalize("GarageBook 1.0\n\nA repair shop manager for small garages.\n" +
            "Visual Programming project, built with C# and Windows Forms.\n\nTeam:\n" + string.Join("\n", Members));
    }

    // A TextBox needs Windows line ends, whatever the source file uses.
    private static string Normalize(string text) => text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
}
