using System.Globalization;
using System.Text;

namespace GarageBook.Core.Services;

public static class CsvWriter
{
    /// <summary>
    /// Uses the separator and number format of the computer's region,
    /// so Excel opens the file in columns.
    /// </summary>
    public static string ToCsv(ReportTable report, CultureInfo culture)
    {
        string separator = culture.TextInfo.ListSeparator;
        var text = new StringBuilder();
        text.AppendLine(string.Join(separator, report.Columns.Select(c => Escape(c, separator))));
        foreach (var row in report.Rows)
            text.AppendLine(string.Join(separator, row.Select(v => Escape(Convert.ToString(v, culture) ?? "", separator))));
        return text.ToString();
    }

    public static async Task WriteAsync(ReportTable report, string path)
    {
        // The UTF-8 mark at the start lets Excel show Cyrillic and Albanian letters.
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        await writer.WriteAsync(ToCsv(report, CultureInfo.CurrentCulture));
    }

    private static string Escape(string value, string separator)
    {
        bool needsQuotes = value.Contains(separator) || value.Contains("\"") || value.Contains("\n");
        return needsQuotes ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
    }
}
