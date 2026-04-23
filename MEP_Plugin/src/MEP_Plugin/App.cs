using System;
using Autodesk.Revit.UI;

namespace MEP_Plugin
{
    public class ResultsDockablePane : IDockablePaneProvider
    {
        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElement = new object(); // Placeholder for a WPF UserControl
            data.InitialState = new DockablePaneState { DockPosition = DockPosition.Bottom };
        }
    }

    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string tabName = "MEP-BR PRO";
            application.CreateRibbonTab(tabName);

            // Tubulações
            RibbonPanel panelPiping = application.CreateRibbonPanel(tabName, "Tubulações");
            panelPiping.AddItem(new PushButtonData("DrawPipe", "Desenhar Tubulação", "MEP_Plugin.dll", "MEP_Plugin.Commands.DrawPipeCmd"));
            panelPiping.AddItem(new PushButtonData("DrawConduit", "Desenhar Eletroduto", "MEP_Plugin.dll", "MEP_Plugin.Commands.DrawConduitCmd"));
            panelPiping.AddItem(new PushButtonData("AutoRoute", "Roteamento Auto", "MEP_Plugin.dll", "MEP_Plugin.Commands.AutoRouteCmd"));

            // Elevação
            RibbonPanel panelElevation = application.CreateRibbonPanel(tabName, "Elevação");
            panelElevation.AddItem(new PushButtonData("AdjustElev", "Ajustar Elevação", "MEP_Plugin.dll", "MEP_Plugin.Commands.AdjustElevationCmd"));

            // Dimensionamento
            RibbonPanel panelSizing = application.CreateRibbonPanel(tabName, "Dimensionamento");
            panelSizing.AddItem(new PushButtonData("HydroSizing", "Hidrossanitário", "MEP_Plugin.dll", "MEP_Plugin.Commands.HydroSizingCmd"));
            panelSizing.AddItem(new PushButtonData("ElecSizing", "Elétrico", "MEP_Plugin.dll", "MEP_Plugin.Commands.ElecSizingCmd"));

            // Análise
            RibbonPanel panelAnalysis = application.CreateRibbonPanel(tabName, "Análise");
            panelAnalysis.AddItem(new PushButtonData("ClashDetect", "Clash Detection", "MEP_Plugin.dll", "MEP_Plugin.Commands.ClashDetectCmd"));
            // Perda de Carga maps to HydroSizingWindow for now
            panelAnalysis.AddItem(new PushButtonData("HeadLoss", "Perda de Carga", "MEP_Plugin.dll", "MEP_Plugin.Commands.HydroSizingCmd"));

            // Gestão de Pedidos / Orçamento
            RibbonPanel panelOrcamento = application.CreateRibbonPanel(tabName, "Orçamento");
            panelOrcamento.AddItem(new PushButtonData("SuppressBalance", "Supressão de Saldo", "MEP_Plugin.dll", "MEP_Plugin.Commands.SuppressOrderBalanceCmd"));

            // Relatórios
            RibbonPanel panelReports = application.CreateRibbonPanel(tabName, "Relatórios");
            panelReports.AddItem(new PushButtonData("BOM", "Quantitativo (BOM)", "MEP_Plugin.dll", "MEP_Plugin.Commands.BOMCmd"));
            panelReports.AddItem(new PushButtonData("ReportPDF", "Relatório PDF", "MEP_Plugin.dll", "MEP_Plugin.Commands.GenerateReportCmd"));

            // Register dockable pane
            var paneId = new DockablePaneId(new Guid("A1B2C3D4-E5F6-4A7B-8C9D-E0F1A2B3C4D5"));
            application.RegisterDockablePane(paneId, "Resultados MEP", new ResultsDockablePane());

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
