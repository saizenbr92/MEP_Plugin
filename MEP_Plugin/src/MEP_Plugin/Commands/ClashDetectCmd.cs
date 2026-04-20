using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Tools;
using MEP_Plugin.Reports;
using System.Linq;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class ClashDetectCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            
            var tool = new ClashDetector();
            var clashes = tool.DetectClashes(doc);

            var vm = new ClashReportViewModel(
                onExport: () => {
                    // Export logic
                },
                onClear: () => {
                    // Clear highlights logic
                }
            );
            
            foreach (var c in clashes) vm.Clashes.Add(c);
            
            var win = new ClashReportWindow(vm);
            win.Show();

            return Result.Succeeded;
        }
    }
}
