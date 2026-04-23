using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEP_Plugin.Models;
using MEP_Plugin.Services;
using MEP_Plugin.UI;

namespace MEP_Plugin.Commands
{
    /// <summary>
    /// Revit external command that analyzes orders with open balances
    /// and provides a UI for suppressing (returning) those balances back to the budget.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class SuppressOrderBalanceCmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // In a real implementation, pedidos and orcamentos would be loaded from
                // Extensible Storage, a database, or an external API.
                // Here we create sample data to demonstrate the suppression flow.

                var (pedidos, orcamentos) = CarregarDadosExemplo();

                var service = new BudgetSuppressionService();

                // Analyze orders with open balances
                var pedidosComSaldo = service.AnalisarPedidosComSaldoAberto(pedidos);

                if (pedidosComSaldo.Count == 0)
                {
                    TaskDialog.Show("Supressão de Saldo",
                        "Nenhum pedido com saldo em aberto foi encontrado.");
                    return Result.Succeeded;
                }

                // Show the suppression window
                var viewModel = new OrderBalanceViewModel(service, pedidos, orcamentos);
                var window = new OrderBalanceWindow(viewModel);
                window.ShowDialog();

                // If suppression was executed, show a summary
                if (viewModel.SupressaoRealizada)
                {
                    var resumoMsg = $"Supressão realizada com sucesso.\n\n" +
                                   $"Resultados:\n";

                    foreach (var resultado in viewModel.Resultados)
                    {
                        resumoMsg += $"  • {resultado}\n";
                    }

                    resumoMsg += $"\nOrçamentos atualizados:\n";
                    foreach (var orc in orcamentos.Values)
                    {
                        resumoMsg += $"  • {orc}\n";
                    }

                    TaskDialog.Show("Resultado da Supressão", resumoMsg);
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"Erro ao executar supressão de saldo: {ex.Message}";
                return Result.Failed;
            }
        }

        /// <summary>
        /// Creates sample data for demonstration. In production, this would
        /// read from Extensible Storage or an external data source.
        /// </summary>
        private (List<Pedido>, Dictionary<string, Orcamento>) CarregarDadosExemplo()
        {
            // Create budgets
            var orcamento1 = new Orcamento
            {
                Id = "ORC-001",
                Codigo = "ORC-2024-001",
                Descricao = "Orçamento Instalações Hidráulicas - Fase 1",
                ValorTotal = 150000m,
                ValorComprometido = 95000m
            };

            var orcamento2 = new Orcamento
            {
                Id = "ORC-002",
                Codigo = "ORC-2024-002",
                Descricao = "Orçamento Instalações Elétricas - Fase 1",
                ValorTotal = 200000m,
                ValorComprometido = 120000m
            };

            var orcamentos = new Dictionary<string, Orcamento>
            {
                { orcamento1.Id, orcamento1 },
                { orcamento2.Id, orcamento2 }
            };

            // Create orders with open balances
            var pedidos = new List<Pedido>
            {
                // Pedido 1: Partially delivered — has open balance
                new Pedido
                {
                    Numero = "PED-2024-001",
                    Fornecedor = "Tigre S.A.",
                    OrcamentoId = orcamento1.Id,
                    Status = StatusPedido.Aberto,
                    DataEmissao = new DateTime(2024, 3, 15),
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "TUB-001", Descricao = "Tubo PVC DN50", Unidade = "m", QuantidadePedida = 100, QuantidadeEntregue = 75, PrecoUnitario = 25.50m },
                        new PedidoItem { Codigo = "JOE-001", Descricao = "Joelho 90° PVC DN50", Unidade = "un", QuantidadePedida = 50, QuantidadeEntregue = 40, PrecoUnitario = 8.90m },
                        new PedidoItem { Codigo = "TEE-001", Descricao = "Tê PVC DN50", Unidade = "un", QuantidadePedida = 30, QuantidadeEntregue = 30, PrecoUnitario = 12.00m }
                    }
                },

                // Pedido 2: Not delivered at all — full open balance
                new Pedido
                {
                    Numero = "PED-2024-002",
                    Fornecedor = "Amanco Wavin",
                    OrcamentoId = orcamento1.Id,
                    Status = StatusPedido.Aberto,
                    DataEmissao = new DateTime(2024, 4, 10),
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "TUB-002", Descricao = "Tubo PVC DN100", Unidade = "m", QuantidadePedida = 200, QuantidadeEntregue = 0, PrecoUnitario = 45.00m },
                        new PedidoItem { Codigo = "CAP-001", Descricao = "Cap PVC DN100", Unidade = "un", QuantidadePedida = 20, QuantidadeEntregue = 0, PrecoUnitario = 15.00m }
                    }
                },

                // Pedido 3: Partially delivered electrical order
                new Pedido
                {
                    Numero = "PED-2024-003",
                    Fornecedor = "Prysmian Cabos",
                    OrcamentoId = orcamento2.Id,
                    Status = StatusPedido.ParcialmenteEntregue,
                    DataEmissao = new DateTime(2024, 2, 20),
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "CAB-001", Descricao = "Cabo 2.5mm² Flex", Unidade = "m", QuantidadePedida = 500, QuantidadeEntregue = 350, PrecoUnitario = 3.80m },
                        new PedidoItem { Codigo = "CAB-002", Descricao = "Cabo 4.0mm² Flex", Unidade = "m", QuantidadePedida = 300, QuantidadeEntregue = 200, PrecoUnitario = 5.20m },
                        new PedidoItem { Codigo = "ELT-001", Descricao = "Eletroduto PVC 3/4\"", Unidade = "m", QuantidadePedida = 150, QuantidadeEntregue = 100, PrecoUnitario = 6.50m }
                    }
                },

                // Pedido 4: Fully delivered — no open balance (should NOT appear)
                new Pedido
                {
                    Numero = "PED-2024-004",
                    Fornecedor = "Schneider Electric",
                    OrcamentoId = orcamento2.Id,
                    Status = StatusPedido.Entregue,
                    DataEmissao = new DateTime(2024, 1, 10),
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "QDL-001", Descricao = "Quadro de Distribuição", Unidade = "un", QuantidadePedida = 5, QuantidadeEntregue = 5, PrecoUnitario = 350.00m }
                    }
                }
            };

            return (pedidos, orcamentos);
        }
    }
}
