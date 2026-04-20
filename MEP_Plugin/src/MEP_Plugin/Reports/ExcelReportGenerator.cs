using ClosedXML.Excel;
using System.Collections.Generic;
using MEP_Plugin.Models;

namespace MEP_Plugin.Reports
{
    public class ExcelReportGenerator
    {
        public void GenerateBom(string filePath, Dictionary<string, int> bomData)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Quantitativo (BOM)");
                
                worksheet.Cell(1, 1).Value = "Item";
                worksheet.Cell(1, 2).Value = "Quantidade";
                
                var headerRange = worksheet.Range("A1:B1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                int row = 2;
                foreach (var kvp in bomData)
                {
                    worksheet.Cell(row, 1).Value = kvp.Key;
                    worksheet.Cell(row, 2).Value = kvp.Value;
                    row++;
                }
                
                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
        }
    }
}
