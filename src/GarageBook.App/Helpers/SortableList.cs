using System.ComponentModel;

namespace GarageBook.App.Helpers;

/// <summary>A list that a DataGridView can sort when the user clicks a column header.</summary>
public class SortableList<T> : BindingList<T>
{
    private PropertyDescriptor? _property;
    private ListSortDirection _direction;

    public SortableList(IEnumerable<T> items) : base(items.ToList())
    {
    }

    protected override bool SupportsSortingCore => true;
    protected override bool IsSortedCore => _property != null;
    protected override PropertyDescriptor? SortPropertyCore => _property;
    protected override ListSortDirection SortDirectionCore => _direction;

    protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
    {
        _property = prop;
        _direction = direction;

        var sorted = direction == ListSortDirection.Ascending
            ? Items.OrderBy(item => prop.GetValue(item)).ToList()
            : Items.OrderByDescending(item => prop.GetValue(item)).ToList();
        for (int i = 0; i < sorted.Count; i++)
            Items[i] = sorted[i];

        OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
    }

    protected override void RemoveSortCore()
    {
        _property = null;
    }
}
