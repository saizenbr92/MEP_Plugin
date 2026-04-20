using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Calculations;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class HydroSizingCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            
            var vm = new HydroSizingViewModel(onApply: () => {
                using (var trans = new Transaction(doc, "Apply Hydro Sizing"))
                {
                    trans.Start();
                    // Update model with sizing results
                    trans.Commit();
                }
            });
            
            var win = new HydroSizingWindow(vm);
            win.Show();

            return Result.Succeeded;
        }
    }
}
