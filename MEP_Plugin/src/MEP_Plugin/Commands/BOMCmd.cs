using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.UI;
using MEP_Plugin.Reports;
using System.Collections.Generic;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class BOMCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var vm = new BOMViewModel(
                exportExcel: () => {
                    var excel = new ExcelReportGenerator();
                    var dict = new Dictionary<string, int> { {"Pipe PVC DN25", 10}, {"Elbow 90 PVC", 5} };
                    excel.GenerateBom("BOM.xlsx", dict);
                },
                exportPdf: () => {
                    // Logic to export BOM to PDF
                }
            );

            vm.LoadData(new List<BOMItem> {
                new BOMItem { Code = "P01", Description = "Pipe PVC", DN_Section = "DN25", Quantity = 10, Unit = "m" },
                new BOMItem { Code = "E01", Description = "Elbow 90 PVC", DN_Section = "DN25", Quantity = 5, Unit = "un" }
            });

            var win = new BOMWindow(vm);
            win.Show();

            return Result.Succeeded;
        }
    }
}
