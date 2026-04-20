using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Tools;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class DrawPipeCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var vm = new PipePropertiesViewModel();
            var win = new PipePropertiesWindow(vm);
            win.Show();

            // Setup external event handler loop for drawing
            var tool = new PipeDrawTool();
            // In real code: ExternalEvent.Create(tool).Raise();

            return Result.Succeeded;
        }
    }
}
