using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ElecSizingCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            
            var vm = new ElecSizingViewModel(onApply: () => {
                using (var trans = new Transaction(doc, "Apply Elec Sizing"))
                {
                    trans.Start();
                    // update model
                    trans.Commit();
                }
            });
            var win = new ElecSizingWindow(vm);
            win.Show();

            return Result.Succeeded;
        }
    }
}
