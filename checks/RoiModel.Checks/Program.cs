using System.Globalization;
using RoiModel.Core;

var grid = new GridPlan(3, 28, 6000, 4000, 500, -800, " B-").CreateLines();
Check(grid.Count == 31, "Grid counts on both axes");
Check(grid[0] == new GridLine("B-1", 500, -1800, 500, 108200), "X grid geometry with offset");
Check(grid[3] == new GridLine("B-A", -500, -800, 13500, -800), "Y grid geometry with offset");
Check(grid[^1].Name == "B-AB", "Grid names extend beyond Z");
Check(Rejects(() => new GridPlan(1, 2, 6000, 4000, 0, 0, "").CreateLines()), "Invalid grid count fails");
Check(Rejects(() => new GridPlan(2, 2, double.NaN, 4000, 0, 0, "").CreateLines()), "Invalid grid spacing fails");

var sheets = new SheetPlan("A-", 8, 2, " แบบแปลน ").CreateLabels();
Check(sheets.SequenceEqual(new[] { new SheetLabel("A-008", "แบบแปลน 008"), new SheetLabel("A-009", "แบบแปลน 009") }),
      "Sheet numbers and titles");
Check(Rejects(() => new SheetPlan("A-", 9999, 2, "Plan").CreateLabels()), "Sheet overflow fails");
Check(Rejects(() => new SheetPlan("A-", 1, 1, " ").CreateLabels()), "Blank sheet title fails");

using var writer = new StringWriter(CultureInfo.GetCultureInfo("fr-FR")) { NewLine = "\n" };
QuantityCsv.Write(writer, new[]
{
    new MeasuredElement("ท่อ", "PVC, 4\"", "=2+2", 1.25, 4, null),
    new MeasuredElement("ท่อ", "PVC, 4\"", "=2+2", 0.5, null, null),
    new MeasuredElement("ผนัง", "พื้นฐาน", "W-01", null, 0, 2.25)
});

var rows = writer.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries);
Check(rows.Length == 3 && rows[0] == QuantityCsv.Header, "CSV header and one row per group");
Check(rows[1] == "\"ท่อ\",\"PVC, 4\"\"\",\"'=2+2\",2,1.75,,", "CSV grouping, escaping, missing data and invariant decimals");
Check(rows[2] == "\"ผนัง\",\"พื้นฐาน\",\"W-01\",1,,0,2.25", "CSV preserves explicit zero measurements");
Console.WriteLine("RoiModel checks passed (12).");

static void Check(bool condition, string check)
{
    if (!condition)
        throw new InvalidOperationException(check);
}

static bool Rejects(Action input)
{
    try
    {
        input();
        return false;
    }
    catch (ArgumentException)
    {
        return true;
    }
}
