using System;
using System.Collections.Generic;
using System.Linq;
using MEP_Plugin.Models;

namespace MEP_Plugin.Services
{
    /// <summary>
    /// Service responsible for analyzing orders with open balances
    /// and performing suppression — returning unused balance back to the budget.
    /// </summary>
    public class BudgetSuppressionService
    {
        /// <summary>
        /// Analyzes a collection of orders and returns only those that have open balances.
        /// </summary>
        /// <param name="pedidos">All orders to analyze.</param>
        /// <returns>Orders that have open balances (saldo em aberto).</returns>
        public List<Pedido> AnalisarPedidosComSaldoAberto(IEnumerable<Pedido> pedidos)
        {
            if (pedidos == null)
                throw new ArgumentNullException(nameof(pedidos));

            return pedidos
                .Where(p => p.TemSaldoAberto &&
                            p.Status != StatusPedido.Cancelado &&
                            p.Status != StatusPedido.Suprimido)
                .OrderByDescending(p => p.SaldoTotalEmAberto)
                .ToList();
        }

        /// <summary>
        /// Calculates the total open balance across all eligible orders.
        /// </summary>
        public decimal CalcularSaldoTotalAberto(IEnumerable<Pedido> pedidos)
        {
            var pedidosComSaldo = AnalisarPedidosComSaldoAberto(pedidos);
            return pedidosComSaldo.Sum(p => p.SaldoTotalEmAberto);
        }

        /// <summary>
        /// Suppresses the open balance of a single order, returning the balance to the linked budget.
        /// The order status is updated to Suprimido if fully suppressed, or ParcialmenteEntregue
        /// if it had partial deliveries.
        /// </summary>
        /// <param name="pedido">The order to suppress.</param>
        /// <param name="orcamento">The budget to return the balance to.</param>
        /// <returns>The result of the suppression operation.</returns>
        public SupressaoResultado SuprimirSaldoPedido(Pedido pedido, Orcamento orcamento)
        {
            if (pedido == null) throw new ArgumentNullException(nameof(pedido));
            if (orcamento == null) throw new ArgumentNullException(nameof(orcamento));

            var resultado = new SupressaoResultado
            {
                PedidoNumero = pedido.Numero,
                OrcamentoCodigo = orcamento.Codigo
            };

            try
            {
                if (!pedido.TemSaldoAberto)
                {
                    resultado.Sucesso = false;
                    resultado.Mensagem = $"Pedido {pedido.Numero} não possui saldo em aberto.";
                    return resultado;
                }

                if (pedido.Status == StatusPedido.Cancelado || pedido.Status == StatusPedido.Suprimido)
                {
                    resultado.Sucesso = false;
                    resultado.Mensagem = $"Pedido {pedido.Numero} já está com status {pedido.Status}. Não é possível suprimir.";
                    return resultado;
                }

                if (pedido.OrcamentoId != orcamento.Id)
                {
                    resultado.Sucesso = false;
                    resultado.Mensagem = $"Pedido {pedido.Numero} não pertence ao orçamento {orcamento.Codigo}.";
                    return resultado;
                }

                decimal saldoAberto = pedido.SaldoTotalEmAberto;

                // Return the open balance to the budget
                orcamento.RetornarSaldo(saldoAberto);

                // Update each item: set ordered quantity = delivered quantity (zeroing balance)
                foreach (var item in pedido.ItensComSaldoAberto)
                {
                    item.QuantidadePedida = item.QuantidadeEntregue;
                }

                // Update order status
                pedido.Status = pedido.ValorTotalEntregue > 0
                    ? StatusPedido.ParcialmenteEntregue
                    : StatusPedido.Suprimido;

                resultado.SaldoSuprimido = saldoAberto;
                resultado.SaldoRetornadoOrcamento = saldoAberto;
                resultado.NovoStatus = pedido.Status;
                resultado.Sucesso = true;
                resultado.Mensagem = $"Saldo de {saldoAberto:C} suprimido com sucesso do pedido {pedido.Numero} e retornado ao orçamento {orcamento.Codigo}.";
            }
            catch (Exception ex)
            {
                resultado.Sucesso = false;
                resultado.Mensagem = $"Erro ao suprimir pedido {pedido.Numero}: {ex.Message}";
            }

            return resultado;
        }

        /// <summary>
        /// Performs batch suppression on all orders with open balances,
        /// returning each order's balance to its respective budget.
        /// </summary>
        /// <param name="pedidos">All orders to process.</param>
        /// <param name="orcamentos">All available budgets (indexed by Id).</param>
        /// <returns>List of suppression results.</returns>
        public List<SupressaoResultado> SuprimirTodosSaldosAbertos(
            IEnumerable<Pedido> pedidos,
            Dictionary<string, Orcamento> orcamentos)
        {
            if (pedidos == null) throw new ArgumentNullException(nameof(pedidos));
            if (orcamentos == null) throw new ArgumentNullException(nameof(orcamentos));

            var resultados = new List<SupressaoResultado>();
            var pedidosComSaldo = AnalisarPedidosComSaldoAberto(pedidos);

            foreach (var pedido in pedidosComSaldo)
            {
                if (orcamentos.TryGetValue(pedido.OrcamentoId, out var orcamento))
                {
                    var resultado = SuprimirSaldoPedido(pedido, orcamento);
                    resultados.Add(resultado);
                }
                else
                {
                    resultados.Add(new SupressaoResultado
                    {
                        PedidoNumero = pedido.Numero,
                        Sucesso = false,
                        Mensagem = $"Orçamento não encontrado para o pedido {pedido.Numero} (OrcamentoId: {pedido.OrcamentoId})."
                    });
                }
            }

            return resultados;
        }

        /// <summary>
        /// Generates a summary report of all orders with open balances.
        /// </summary>
        public SupressaoResumo GerarResumo(IEnumerable<Pedido> pedidos)
        {
            var pedidosComSaldo = AnalisarPedidosComSaldoAberto(pedidos);

            return new SupressaoResumo
            {
                TotalPedidosAnalisados = pedidos.Count(),
                TotalPedidosComSaldo = pedidosComSaldo.Count,
                ValorTotalSaldoAberto = pedidosComSaldo.Sum(p => p.SaldoTotalEmAberto),
                ValorTotalPedidos = pedidosComSaldo.Sum(p => p.ValorTotalPedido),
                ValorTotalEntregue = pedidosComSaldo.Sum(p => p.ValorTotalEntregue),
                PedidosComSaldo = pedidosComSaldo
            };
        }
    }

    /// <summary>
    /// Summary of the suppression analysis.
    /// </summary>
    public class SupressaoResumo
    {
        public int TotalPedidosAnalisados { get; set; }
        public int TotalPedidosComSaldo { get; set; }
        public decimal ValorTotalSaldoAberto { get; set; }
        public decimal ValorTotalPedidos { get; set; }
        public decimal ValorTotalEntregue { get; set; }
        public List<Pedido> PedidosComSaldo { get; set; } = new List<Pedido>();

        public override string ToString() =>
            $"Resumo: {TotalPedidosComSaldo}/{TotalPedidosAnalisados} pedidos com saldo aberto. " +
            $"Valor total em aberto: {ValorTotalSaldoAberto:C}";
    }
}
