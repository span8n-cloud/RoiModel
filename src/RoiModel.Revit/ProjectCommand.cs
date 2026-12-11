using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RoiModel.Revit;

public abstract class ProjectCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
    {
        if (data.Application.ActiveUIDocument is not { } active || active.Document.IsFamilyDocument)
        {
            message = "เปิดไฟล์โปรเจกต์ Revit ก่อนใช้คำสั่ง";
            return Result.Failed;
        }

        try
        {
            return Run(active, data.Application.MainWindowHandle);
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }
        catch (Exception ex)
        {
            message = ex.Message;
            return Result.Failed;
        }
    }

    protected abstract Result Run(UIDocument active, IntPtr owner);

    protected static void Edit(Document document, string name, Action work)
    {
        using var transaction = new Transaction(document, name);
        if (transaction.Start() != TransactionStatus.Started)
            throw new InvalidOperationException("เริ่มแก้ไขโปรเจกต์ไม่ได้");

        var failureOptions = transaction.GetFailureHandlingOptions();
        failureOptions.SetClearAfterRollback(true);
        transaction.SetFailureHandlingOptions(failureOptions);

        work();
        if (transaction.Commit() != TransactionStatus.Committed)
            throw new InvalidOperationException("Revit บันทึกชุดการเปลี่ยนแปลงไม่ได้");
    }
}
