using GarageBook.App.Dialogs;
using GarageBook.App.Helpers;
using GarageBook.Core.Models;
using GarageBook.Core.Services;

namespace GarageBook.App.Pages;

/// <summary>One column per status. A car moves to the next column with drag and drop.</summary>
public partial class BoardPage : UserControl, IPage
{
    private const int DeliveredDays = 30;

    private readonly AppServices _services;
    private readonly Dictionary<ListBox, JobStatus> _columns;
    private Point _mouseDownAt;
    private bool _isUpdating;

    public BoardPage(AppServices services)
    {
        InitializeComponent();
        _services = services;
        Theme.SetUpPrimaryButton(btnForward);
        _columns = new Dictionary<ListBox, JobStatus>
        {
            [lstWaiting] = JobStatus.Waiting,
            [lstInProgress] = JobStatus.InProgress,
            [lstReady] = JobStatus.Ready,
            [lstDelivered] = JobStatus.Delivered
        };
    }

    public void RefreshPage()
    {
        int selectedId = SelectedJob?.Id ?? 0;
        _isUpdating = true;
        foreach (var column in _columns)
        {
            var list = column.Key;
            var jobs = _services.Jobs.Search(new JobFilter { Status = column.Value })
                .Where(j => j.IsOpen || j.DeliveredOn >= DateTime.Today.AddDays(-DeliveredDays));
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var job in jobs)
            {
                int index = list.Items.Add(job);
                if (job.Id == selectedId)
                    list.SelectedIndex = index;
            }
            list.EndUpdate();
        }
        _isUpdating = false;

        lblWaiting.Text = $"Waiting ({lstWaiting.Items.Count})";
        lblInProgress.Text = $"In progress ({lstInProgress.Items.Count})";
        lblReady.Text = $"Ready ({lstReady.Items.Count})";
        lblDelivered.Text = $"Delivered, last {DeliveredDays} days ({lstDelivered.Items.Count})";
        UpdateButtons();
    }

    private RepairJob? SelectedJob =>
        _columns.Keys.Select(list => list.SelectedItem).OfType<RepairJob>().FirstOrDefault();

    private void UpdateButtons()
    {
        var status = SelectedJob?.Status;
        btnBack.Enabled = status == JobStatus.InProgress || status == JobStatus.Ready;
        btnForward.Enabled = status != null && status != JobStatus.Delivered;
    }

    private void List_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isUpdating || sender is not ListBox active)
            return;

        // Only one car can be selected on the whole board.
        _isUpdating = true;
        if (active.SelectedIndex >= 0)
        {
            foreach (var list in _columns.Keys.Where(l => l != active))
                list.ClearSelected();
        }
        _isUpdating = false;
        UpdateButtons();
    }

    private async void btnForward_Click(object? sender, EventArgs e) => await MoveSelectedAsync(+1);

    private async void btnBack_Click(object? sender, EventArgs e) => await MoveSelectedAsync(-1);

    private async Task MoveSelectedAsync(int step)
    {
        if (SelectedJob is { } job)
            await Ui.RunAsync(() => _services.Jobs.MoveAsync(job.Id, job.Status + step));
    }

    private void List_DoubleClick(object? sender, EventArgs e)
    {
        if (SelectedJob is { } job)
            JobForm.Open(this, _services, job);
    }

    private void List_MouseDown(object? sender, MouseEventArgs e) => _mouseDownAt = e.Location;

    private void List_MouseMove(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || sender is not ListBox { SelectedItem: RepairJob job } list)
            return;

        // Wait until the mouse really moves, so a normal click still works.
        var limit = SystemInformation.DragSize;
        bool isDragging = Math.Abs(e.X - _mouseDownAt.X) > limit.Width || Math.Abs(e.Y - _mouseDownAt.Y) > limit.Height;
        if (isDragging)
            list.DoDragDrop(job.Id.ToString(), DragDropEffects.Move);
    }

    private void List_DragEnter(object? sender, DragEventArgs e)
    {
        bool isJob = e.Data?.GetData(DataFormats.Text) is string text && int.TryParse(text, out _);
        e.Effect = isJob ? DragDropEffects.Move : DragDropEffects.None;
    }

    private async void List_DragDrop(object? sender, DragEventArgs e)
    {
        if (sender is not ListBox target || !int.TryParse(e.Data?.GetData(DataFormats.Text) as string, out int jobId))
            return;

        var newStatus = _columns[target];
        if (_services.Jobs.Find(jobId) is { } job && job.Status != newStatus)
            await Ui.RunAsync(() => _services.Jobs.MoveAsync(jobId, newStatus));
    }

    private void List_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ListBox list || e.Index < 0 || e.Index >= list.Items.Count || list.Items[e.Index] is not RepairJob job)
            return;

        var vehicle = _services.Jobs.VehicleOf(job);
        bool isSelected = (e.State & DrawItemState.Selected) != 0;
        bool isOverdue = job.IsOverdue(DateTime.Today);

        using (var background = new SolidBrush(list.BackColor))
            e.Graphics.FillRectangle(background, e.Bounds);

        var card = new Rectangle(e.Bounds.X + 6, e.Bounds.Y + 6, e.Bounds.Width - 13, e.Bounds.Height - 7);
        using (var fill = new SolidBrush(Color.White))
            e.Graphics.FillRectangle(fill, card);
        using (var border = new Pen(isSelected ? Theme.Accent : Theme.Line, isSelected ? 2 : 1))
            e.Graphics.DrawRectangle(border, card);

        string date = job.DeliveredOn.HasValue ? $"Delivered {job.DeliveredOn:dd.MM.yyyy}"
            : isOverdue ? $"Late, due {job.DueOn:dd.MM.yyyy}"
            : $"Due {job.DueOn:dd.MM.yyyy}";

        int line = (card.Height - 8) / 3;
        using var plateFont = new Font(list.Font, FontStyle.Bold);
        DrawLine(e.Graphics, vehicle == null ? "" : $"{vehicle.Plate}  {vehicle.Make}", plateFont, card, 0, line, Theme.Text);
        DrawLine(e.Graphics, job.Description, list.Font, card, 1, line, Theme.Text);
        DrawLine(e.Graphics, date, list.Font, card, 2, line, isOverdue ? Theme.Warning : Theme.MutedText);
    }

    private static void DrawLine(Graphics graphics, string text, Font font, Rectangle card, int number, int height, Color color)
    {
        var area = new Rectangle(card.X + 8, card.Y + 4 + number * height, card.Width - 12, height);
        TextRenderer.DrawText(graphics, text, font, area, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
