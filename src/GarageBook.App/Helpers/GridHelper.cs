using System.ComponentModel;

namespace GarageBook.App.Helpers;

/// <summary>Same look and behavior for every table in the program.</summary>
public static class GridHelper
{
    public static void SetUp(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 30;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Theme.Line;

        var header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = Color.White;
        header.ForeColor = Theme.MutedText;
        header.SelectionBackColor = Color.White;
        header.SelectionForeColor = Theme.MutedText;

        var cell = grid.DefaultCellStyle;
        cell.BackColor = Color.White;
        cell.ForeColor = Theme.Text;
        cell.SelectionBackColor = Color.FromArgb(211, 235, 237);
        cell.SelectionForeColor = Theme.Text;
    }

    /// <param name="weight">Relative width: a column with 200 is twice as wide as one with 100.</param>
    /// <param name="format">For example "N2" for money or "dd.MM.yyyy" for dates.</param>
    public static void AddColumn(DataGridView grid, string header, string property, int weight, string format = "")
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            Name = property,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.Automatic
        };
        column.DefaultCellStyle.Format = format;
        if (format.StartsWith("N", StringComparison.Ordinal))
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        grid.Columns.Add(column);
    }

    /// <summary>Shows the rows and keeps the user's selected row and sorting.</summary>
    public static void Show<T>(DataGridView grid, IEnumerable<T> rows) where T : IRow
    {
        int selectedId = SelectedId(grid);
        string? sortedBy = grid.SortedColumn?.Name;
        var direction = grid.SortOrder == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending;

        grid.DataSource = new SortableList<T>(rows);
        if (sortedBy != null)
            grid.Sort(grid.Columns[sortedBy]!, direction);

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.DataBoundItem is IRow item && item.Id == selectedId)
                grid.CurrentCell = row.Cells[0];
        }
    }

    public static int SelectedId(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as IRow)?.Id ?? 0;
}
