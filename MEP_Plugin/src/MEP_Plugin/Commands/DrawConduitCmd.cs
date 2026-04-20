using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.Tools;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class DrawConduitCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var tool = new ConduitDrawTool();
            // Ext event raise
            return Result.Succeeded;
        }
    }
}
