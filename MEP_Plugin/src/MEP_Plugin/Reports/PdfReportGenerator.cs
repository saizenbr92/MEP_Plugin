using System.Collections.Generic;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MEP_Plugin.Models;
using System;

namespace MEP_Plugin.Reports
{
    public class PdfReportGenerator
    {
        public void Generate(string filePath, string projectName, List<HydroResult> hydroResults, List<ElecResult> elecResults, List<ClashResult> clashResults)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, projectName));
                    page.Content().Element(c => ComposeContent(c, hydroResults, elecResults, clashResults));
                    page.Footer().Element(ComposeFooter);
                });
            })
            .GeneratePdf(filePath);
        }

        private void ComposeHeader(IContainer container, string projectName)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text($"Relatório de Instalações - {projectName}").FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);
                    column.Item().Text($"Data: {DateTime.Now:dd/MM/yyyy}").FontSize(14);
                });
            });
        }

        private void ComposeContent(IContainer container, List<HydroResult> hydro, List<ElecResult> elec, List<ClashResult> clashes)
        {
            container.PaddingVertical(1, Unit.Centimetre).Column(column =>
            {
                column.Spacing(20);

                if (hydro.Count > 0)
                {
                    column.Item().Text("Resumo Hidráulico").FontSize(14).SemiBold();
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Pipe ID");
                            header.Cell().Element(CellStyle).Text("DN (mm)");
                            header.Cell().Element(CellStyle).Text("Velocity (m/s)");
                            header.Cell().Element(CellStyle).Text("Head Loss (m)");
                            header.Cell().Element(CellStyle).Text("Status");

                            static IContainer CellStyle(IContainer c) => c.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                        });

                        foreach (var res in hydro)
                        {
                            string status = res.IsValid ? "OK" : "NOK";
                            var color = res.IsValid ? Colors.White : Colors.Red.Lighten4;

                            table.Cell().Background(color).Element(Block).Text(res.ElementId);
                            table.Cell().Background(color).Element(Block).Text(res.RecommendedDN.ToString());
                            table.Cell().Background(color).Element(Block).Text(res.CalculatedVelocity.ToString("F2"));
                            table.Cell().Background(color).Element(Block).Text(res.CalculatedHeadLoss.ToString("F2"));
                            table.Cell().Background(color).Element(Block).Text(status);
                            
                            static IContainer Block(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                        }
                    });
                }
                
                // Add more tables for electrical and clashes here similarly...
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(x =>
            {
                x.Span("Instalações PRO — CR Duarte Engenharia — Revit Plugin");
                x.Span(" | Página ");
                x.CurrentPageNumber();
                x.Span(" de ");
                x.TotalPages();
            });
        }
    }
}
