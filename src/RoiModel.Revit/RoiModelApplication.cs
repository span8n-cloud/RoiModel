using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RoiModel.Revit;

public sealed class RoiModelApplication : IExternalApplication
{
    public Result OnStartup(UIControlledApplication application)
    {
        const string tab = "RoiModel";
        application.CreateRibbonTab(tab);

        AddButton<GridCommand>(application.CreateRibbonPanel(tab, "โมเดล"), "สร้างกริด",
            "สร้างกริดตรงสองแนวด้วยจำนวน ระยะ และพิกัดที่กำหนด");
        AddButton<SheetCommand>(application.CreateRibbonPanel(tab, "เอกสาร"), "สร้างแผ่นแบบ",
            "สร้างแผ่นแบบหลายแผ่น พร้อมตั้งหมายเลขและชื่อให้เป็นชุด");
        AddButton<QuantityCommand>(application.CreateRibbonPanel(tab, "ปริมาณงาน"), "ส่งออกปริมาณ",
            "รวมจำนวน ความยาว พื้นที่ และปริมาตรตามประเภทและส่งออก CSV");

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application) => Result.Succeeded;

    private static void AddButton<TCommand>(RibbonPanel panel, string text, string description)
        where TCommand : IExternalCommand
    {
        var data = new PushButtonData(typeof(TCommand).Name, text, typeof(TCommand).Assembly.Location,
                                      typeof(TCommand).FullName!)
        {
            ToolTip = description,
            AvailabilityClassName = typeof(ProjectAvailability).FullName!
        };
        panel.AddItem(data);
    }
}

public sealed class ProjectAvailability : IExternalCommandAvailability
{
    public bool IsCommandAvailable(UIApplication application, CategorySet selectedCategories) =>
        application.ActiveUIDocument?.Document is { IsFamilyDocument: false };
}
