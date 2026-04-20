namespace Autodesk.Revit.UI
{
    public interface IExternalApplication { }
    public interface IExternalCommand { }
    public interface IExternalEventHandler { }
    public class UIApplication { }
    public class UIDocument { public Autodesk.Revit.DB.Document Document { get; } }
    public class Result { }
    public class ExternalCommandData { public UIApplication Application { get; } }
}
