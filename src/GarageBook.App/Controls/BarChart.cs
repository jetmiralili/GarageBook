using GarageBook.App.Helpers;
using GarageBook.Core.Services;

namespace GarageBook.App.Controls;

/// <summary>A simple bar chart, drawn by our own code in OnPaint.</summary>
public class BarChart : Control
{
    private const int MaxBars = 12;
    private const int MaxBarWidth = 72;

    private List<ChartPoint> _points = new();

    public BarChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void ShowPoints(IEnumerable<ChartPoint> points)
    {
        _points = points.Take(MaxBars).ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        decimal max = _points.Count == 0 ? 0 : _points.Max(p => p.Value);
        if (max <= 0)
        {
            DrawText(e.Graphics, "Nothing to show for this period.", ClientRectangle, Theme.MutedText);
            return;
        }

        int textHeight = Font.Height + 6;
        int bottom = Height - textHeight - 6;
        int maxBarHeight = bottom - textHeight - 8;
        int slot = (Width - 20) / _points.Count;
        int barWidth = Math.Min(MaxBarWidth, slot * 6 / 10);

        using var barBrush = new SolidBrush(Theme.Accent);
        using var linePen = new Pen(Theme.Line);
        e.Graphics.DrawLine(linePen, 10, bottom, Width - 10, bottom);

        for (int i = 0; i < _points.Count; i++)
        {
            var point = _points[i];
            int x = 10 + i * slot;
            int barHeight = (int)(point.Value / max * maxBarHeight);
            e.Graphics.FillRectangle(barBrush, x + (slot - barWidth) / 2, bottom - barHeight, barWidth, barHeight);

            DrawText(e.Graphics, point.Value.ToString("N0"),
                new Rectangle(x, bottom - barHeight - textHeight, slot, textHeight), Theme.Text);
            DrawText(e.Graphics, point.Label, new Rectangle(x + 2, bottom + 4, slot - 4, textHeight), Theme.MutedText);
        }
    }

    private void DrawText(Graphics graphics, string text, Rectangle area, Color color)
    {
        TextRenderer.DrawText(graphics, text, Font, area, color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
