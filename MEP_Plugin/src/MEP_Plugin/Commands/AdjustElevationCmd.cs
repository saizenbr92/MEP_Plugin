using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Tools;
using System.Collections.Generic;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class AdjustElevationCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            
            var vm = new ElevationViewModel(
                applySelection: () => {
                    var tool = new ElevationAdjuster();
                    tool.AdjustElevation(doc, new List<ElementId>(), 100); // placeholder
                },
                applySystem: () => {
                    // Traverse system and adjust
                }
            );

            var win = new ElevationWindow(vm);
            win.ShowDialog();

            return Result.Succeeded;
        }
    }
}
