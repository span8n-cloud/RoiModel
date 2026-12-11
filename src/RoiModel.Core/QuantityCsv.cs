using System.Globalization;

namespace RoiModel.Core;

public sealed record MeasuredElement(string Category, string Family, string Type, double? LengthM,
                                     double? AreaM2, double? VolumeM3);

public static class QuantityCsv
{
    public const string Header = "Category,Family,Type,Count,Length (m),Area (m2),Volume (m3)";

    public static void Write(TextWriter writer, IEnumerable<MeasuredElement> elements)
    {
        var groups = elements.GroupBy(element => (element.Category, element.Family, element.Type))
            .OrderBy(group => group.Key.Category, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Family, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Type, StringComparer.Ordinal);

        writer.WriteLine(Header);
        foreach (var group in groups)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                CsvText(group.Key.Category),
                CsvText(group.Key.Family),
                CsvText(group.Key.Type),
                group.Count().ToString(CultureInfo.InvariantCulture),
                MetricTotal(group.Select(element => element.LengthM)),
                MetricTotal(group.Select(element => element.AreaM2)),
                MetricTotal(group.Select(element => element.VolumeM3))
            }));
        }
    }

    private static string MetricTotal(IEnumerable<double?> values)
    {
        double total = 0;
        foreach (double? value in values)
        {
            if (!value.HasValue || !double.IsFinite(value.Value) || value.Value < 0)
                return string.Empty;
            total += value.Value;
        }

        return total.ToString("0.######", CultureInfo.InvariantCulture);
    }

    private static string CsvText(string text)
    {
        // A quoted CSV cell can still become a formula in spreadsheet software.
        string trimmed = text.TrimStart();
        if (text.StartsWith('\t') || text.StartsWith('\r') || text.StartsWith('\n') ||
            (trimmed.Length > 0 && "=+-@＝＋－＠".Contains(trimmed[0])))
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
