using System.Globalization;

namespace RoiModel.Core;

public sealed record GridPlan(int Columns, int Rows, double ColumnSpacingMm, double RowSpacingMm,
                              double OriginXMm, double OriginYMm, string Prefix)
{
    public IReadOnlyList<GridLine> CreateLines()
    {
        if (Columns is < 2 or > 30 || Rows is < 2 or > 30)
            throw new ArgumentException("จำนวนแนวกริดต้องอยู่ระหว่าง 2 ถึง 30");

        if (!IsBetween(ColumnSpacingMm, 100, 30_000) || !IsBetween(RowSpacingMm, 100, 30_000))
            throw new ArgumentException("ระยะกริดต้องอยู่ระหว่าง 100 ถึง 30,000 มม.");

        if (!IsBetween(OriginXMm, -1_000_000, 1_000_000) || !IsBetween(OriginYMm, -1_000_000, 1_000_000))
            throw new ArgumentException("พิกัดจุดเริ่มต้องอยู่ระหว่าง -1,000,000 ถึง 1,000,000 มม.");

        string prefix = Prefix.Trim();
        double maxX = OriginXMm + (Columns - 1) * ColumnSpacingMm;
        double maxY = OriginYMm + (Rows - 1) * RowSpacingMm;
        const double marginMm = 1000;
        var lines = new List<GridLine>(Columns + Rows);

        for (int column = 0; column < Columns; column++)
        {
            double x = OriginXMm + column * ColumnSpacingMm;
            string name = prefix + (column + 1).ToString(CultureInfo.InvariantCulture);
            lines.Add(new GridLine(name, x, OriginYMm - marginMm, x, maxY + marginMm));
        }

        for (int row = 0; row < Rows; row++)
        {
            double y = OriginYMm + row * RowSpacingMm;
            lines.Add(new GridLine(prefix + RowName(row), OriginXMm - marginMm, y, maxX + marginMm, y));
        }

        return lines;
    }

    private static bool IsBetween(double value, double min, double max) => min <= value && value <= max;

    private static string RowName(int row)
    {
        char suffix = (char)('A' + row % 26);
        return row < 26 ? suffix.ToString() : $"A{suffix}";
    }
}

public sealed record GridLine(string Name, double StartXMm, double StartYMm, double EndXMm, double EndYMm);
