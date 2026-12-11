using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RoiModel.Core;
using RevitDialog = Autodesk.Revit.UI.TaskDialog;

namespace RoiModel.Revit;

[Transaction(TransactionMode.Manual)]
public sealed class GridCommand : ProjectCommand
{
    protected override Result Run(UIDocument active, IntPtr owner)
    {
        if (active.ActiveView is not ViewPlan)
        {
            RevitDialog.Show("RoiModel", "เปิดมุมมองแปลนก่อนสร้างกริด");
            return Result.Cancelled;
        }

        using var dialog = new EntryDialog("สร้างกริด", "เริ่มจากพิกัด X และ Y ในระบบพิกัดภายในโปรเจกต์ ใช้หน่วยมิลลิเมตร", "สร้างกริด");
        var columns = dialog.AddNumber("จำนวนแนวตาม X", 5, 2, 30);
        var rows = dialog.AddNumber("จำนวนแนวตาม Y", 4, 2, 30);
        var columnSpacing = dialog.AddNumber("ระยะตาม X (มม.)", 6000, 100, 30_000, 1);
        var rowSpacing = dialog.AddNumber("ระยะตาม Y (มม.)", 4000, 100, 30_000, 1);
        var originX = dialog.AddNumber("พิกัดเริ่ม X (มม.)", 0, -1_000_000, 1_000_000, 1);
        var originY = dialog.AddNumber("พิกัดเริ่ม Y (มม.)", 0, -1_000_000, 1_000_000, 1);
        var prefix = dialog.AddText("คำนำหน้าชื่อกริด", "", 20);
        if (dialog.ShowDialog(new RevitWindow(owner)) != System.Windows.Forms.DialogResult.OK)
            return Result.Cancelled;

        var plan = new GridPlan((int)columns.Value, (int)rows.Value, (double)columnSpacing.Value,
                                (double)rowSpacing.Value, (double)originX.Value, (double)originY.Value,
                                prefix.Text);
        var lines = plan.CreateLines();
        var document = active.Document;

        // Categories include straight, arc and multi-segment grids already in the project.
        var existingNames = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_Grids)
            .WhereElementIsNotElementType().Select(element => element.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var conflict = lines.FirstOrDefault(line => existingNames.Contains(line.Name));
        if (conflict != null)
        {
            RevitDialog.Show("RoiModel", $"มีกริดชื่อ {conflict.Name} แล้ว ใช้คำนำหน้าชุดใหม่แล้วลองอีกครั้ง");
            return Result.Cancelled;
        }

        Edit(document, "RoiModel - Create grids", () =>
        {
            foreach (var line in lines)
            {
                var start = ToPoint(line.StartXMm, line.StartYMm);
                var end = ToPoint(line.EndXMm, line.EndYMm);
                var grid = Grid.Create(document, Line.CreateBound(start, end));
                grid.Name = line.Name;
            }
        });

        RevitDialog.Show("RoiModel", $"สร้างกริด {lines.Count} แนวแล้ว");
        return Result.Succeeded;
    }

    private static XYZ ToPoint(double xMm, double yMm) => new(
        UnitUtils.ConvertToInternalUnits(xMm, UnitTypeId.Millimeters),
        UnitUtils.ConvertToInternalUnits(yMm, UnitTypeId.Millimeters), 0);
}
