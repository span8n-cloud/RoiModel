using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RoiModel.Core;
using RevitDialog = Autodesk.Revit.UI.TaskDialog;

namespace RoiModel.Revit;

[Transaction(TransactionMode.Manual)]
public sealed class SheetCommand : ProjectCommand
{
    protected override Result Run(UIDocument active, IntPtr owner)
    {
        var document = active.Document;
        var titleBlocks = new FilteredElementCollector(document)
            .OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfType<FamilySymbol>()
            .Select(symbol => new TitleBlockChoice(symbol.Id, $"{symbol.FamilyName} / {((Element)symbol).Name}"))
            .OrderBy(option => option.Label, StringComparer.CurrentCultureIgnoreCase).ToList();
        titleBlocks.Insert(0, new TitleBlockChoice(ElementId.InvalidElementId, "แผ่นเปล่า"));

        using var dialog = new EntryDialog("สร้างแผ่นแบบ", "ตั้งหมายเลขต่อเนื่องและเลือกกรอบแผ่นแบบที่โหลดอยู่ในโปรเจกต์", "สร้างแผ่น");
        var prefix = dialog.AddText("คำนำหน้าหมายเลข", "A-", 20);
        var start = dialog.AddNumber("ลำดับแรก", 1, 1, 9999);
        var count = dialog.AddNumber("จำนวนแผ่น", 5, 1, 100);
        var title = dialog.AddText("ชื่อชุดแผ่นแบบ", "แปลนสถาปัตยกรรม", 100);
        var block = dialog.AddChoice("กรอบแผ่นแบบ", titleBlocks.ToArray());
        if (dialog.ShowDialog(new RevitWindow(owner)) != System.Windows.Forms.DialogResult.OK)
            return Result.Cancelled;

        var chosenBlock = (TitleBlockChoice)block.SelectedItem!;
        var labels = new SheetPlan(prefix.Text, (int)start.Value, (int)count.Value, title.Text).CreateLabels();
        var existingNumbers = new FilteredElementCollector(document).OfClass(typeof(ViewSheet)).OfType<ViewSheet>()
            .Select(sheet => sheet.SheetNumber).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var conflict = labels.FirstOrDefault(label => existingNumbers.Contains(label.Number));
        if (conflict != null)
        {
            RevitDialog.Show("RoiModel", $"มีแผ่นหมายเลข {conflict.Number} แล้ว เปลี่ยนคำนำหน้าหรือลำดับแรกแล้วลองอีกครั้ง");
            return Result.Cancelled;
        }

        Edit(document, "RoiModel - Create sheets", () =>
        {
            foreach (var label in labels)
            {
                var sheet = ViewSheet.Create(document, chosenBlock.Id);
                sheet.SheetNumber = label.Number;
                sheet.Name = label.Title;
            }
        });

        RevitDialog.Show("RoiModel", $"สร้างแผ่นแบบ {labels.Count} แผ่นแล้ว");
        return Result.Succeeded;
    }

    private sealed record TitleBlockChoice(ElementId Id, string Label)
    {
        public override string ToString() => Label;
    }
}
