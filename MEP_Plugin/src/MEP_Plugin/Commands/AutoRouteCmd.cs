using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Tools;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class AutoRouteCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            
            var vm = new AutoRouteViewModel(onRoute: () => {
                var router = new AutoRouter();
                router.Route(doc, new ElementId(), new ElementId(), 0, 50, 100);
            });
            var win = new AutoRouteWindow(vm);
            win.ShowDialog();

            return Result.Succeeded;
        }
    }
}
