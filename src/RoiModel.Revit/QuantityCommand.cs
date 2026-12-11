using System.IO;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RoiModel.Core;
using RevitDialog = Autodesk.Revit.UI.TaskDialog;

namespace RoiModel.Revit;

[Transaction(TransactionMode.ReadOnly)]
public sealed class QuantityCommand : ProjectCommand
{
    private static readonly BuiltInCategory[] Categories =
    [
        BuiltInCategory.OST_Walls, BuiltInCategory.OST_Floors, BuiltInCategory.OST_Roofs,
        BuiltInCategory.OST_Ceilings, BuiltInCategory.OST_StructuralColumns, BuiltInCategory.OST_Columns,
        BuiltInCategory.OST_StructuralFraming, BuiltInCategory.OST_StructuralFoundation,
        BuiltInCategory.OST_Doors, BuiltInCategory.OST_Windows, BuiltInCategory.OST_PipeCurves,
        BuiltInCategory.OST_PipeFitting, BuiltInCategory.OST_DuctCurves, BuiltInCategory.OST_DuctFitting
    ];

    protected override Result Run(UIDocument active, IntPtr owner)
    {
        var document = active.Document;
        var selection = active.Selection.GetElementIds();
        bool hasSelection = selection.Count > 0;
        using var collector = hasSelection
            ? new FilteredElementCollector(document, selection)
            : new FilteredElementCollector(document);

        var measurements = collector.WhereElementIsNotElementType()
            .WherePasses(new ElementMulticategoryFilter(Categories))
            .Select(element => ReadMeasurements(document, element)).ToList();
        if (measurements.Count == 0)
        {
            RevitDialog.Show("RoiModel", "ไม่พบชิ้นงานในหมวดที่รองรับสำหรับการส่งออก");
            return Result.Cancelled;
        }

        using var save = new System.Windows.Forms.SaveFileDialog
        {
            Title = hasSelection ? "ส่งออกปริมาณจากรายการที่เลือก" : "ส่งออกปริมาณจากโปรเจกต์",
            Filter = "CSV (*.csv)|*.csv",
            FileName = "RoiModel-Quantities.csv",
            DefaultExt = "csv",
            AddExtension = true,
            OverwritePrompt = true
        };
        if (save.ShowDialog(new RevitWindow(owner)) != System.Windows.Forms.DialogResult.OK)
            return Result.Cancelled;

        WriteFile(save.FileName, measurements);
        RevitDialog.Show("RoiModel", $"ส่งออกปริมาณจาก {measurements.Count} ชิ้นแล้ว\n{save.FileName}");
        return Result.Succeeded;
    }

    private static MeasuredElement ReadMeasurements(Document document, Element element)
    {
        Element? type = document.GetElement(element.GetTypeId());
        return new MeasuredElement(element.Category?.Name ?? string.Empty,
            (type as ElementType)?.FamilyName ?? string.Empty, type?.Name ?? element.Name,
            ReadMetric(element, BuiltInParameter.CURVE_ELEM_LENGTH, UnitTypeId.Meters),
            ReadMetric(element, BuiltInParameter.HOST_AREA_COMPUTED, UnitTypeId.SquareMeters),
            ReadMetric(element, BuiltInParameter.HOST_VOLUME_COMPUTED, UnitTypeId.CubicMeters));
    }

    private static double? ReadMetric(Element element, BuiltInParameter id, ForgeTypeId outputUnit)
    {
        var parameter = element.get_Parameter(id);
        if (parameter is not { HasValue: true, StorageType: StorageType.Double })
            return null;

        return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), outputUnit);
    }

    private static void WriteFile(string destination, IEnumerable<MeasuredElement> measurements)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(destination))!;
        string temporary = Path.Combine(directory, $".roimodel-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(output, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
                QuantityCsv.Write(writer, measurements);

            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
