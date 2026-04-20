using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.Reports;
using System.Collections.Generic;
using MEP_Plugin.Models;

namespace MEP_Plugin.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class GenerateReportCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var pdfGen = new PdfReportGenerator();
            // Hardcoded path for the sake of the command implementation. In a real scenario, use SaveFileDialog.
            pdfGen.Generate("MEP_Report.pdf", "Project Alpha", new List<HydroResult>(), new List<ElecResult>(), new List<ClashResult>());
            
            System.Windows.MessageBox.Show("Report generated successfully!");

            return Result.Succeeded;
        }
    }
}
