namespace Autodesk.Revit.UI
{
    public interface IExternalApplication { }
    public interface IExternalCommand { }
    public interface IExternalEventHandler { }
    public partial class UIApplication { }
    public class UIDocument { public Autodesk.Revit.DB.Document Document { get; } }
    
    public class ExternalCommandData { public UIApplication Application { get; } }
}
namespace Autodesk.Revit.UI
{
    // Extending existing UIApplication
    public partial class UIApplication 
    {
        public UIDocument ActiveUIDocument { get; set; }
    }
}
namespace Autodesk.Revit.UI
{
    public class Result
    {
        public static Result Succeeded { get; } = new Result();
        public static Result Failed { get; } = new Result();
        public static Result Cancelled { get; } = new Result();
    }
}
