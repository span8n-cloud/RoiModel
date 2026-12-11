using System.Globalization;

namespace RoiModel.Core;

public sealed record SheetPlan(string Prefix, int FirstNumber, int Count, string BaseTitle)
{
    public IReadOnlyList<SheetLabel> CreateLabels()
    {
        if (FirstNumber is < 1 or > 9999 || Count is < 1 or > 100 || FirstNumber + Count - 1 > 9999)
            throw new ArgumentException("ตรวจจำนวนแผ่นและเลขลำดับ ให้เลขแผ่นสุดท้ายไม่เกิน 9999");

        string title = BaseTitle.Trim();
        if (title.Length == 0)
            throw new ArgumentException("กรอกชื่อชุดแผ่นแบบ");

        string prefix = Prefix.Trim();
        var labels = new List<SheetLabel>(Count);
        foreach (int number in Enumerable.Range(FirstNumber, Count))
        {
            string formattedNumber = number.ToString("D3", CultureInfo.InvariantCulture);
            labels.Add(new SheetLabel(prefix + formattedNumber, $"{title} {formattedNumber}"));
        }

        return labels;
    }
}

public sealed record SheetLabel(string Number, string Title);
