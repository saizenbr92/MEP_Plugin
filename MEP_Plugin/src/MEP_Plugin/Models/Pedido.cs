using System;
using System.Collections.Generic;
using System.Linq;

namespace MEP_Plugin.Models
{
    /// <summary>
    /// Status of an order (pedido).
    /// </summary>
    public enum StatusPedido
    {
        /// <summary>Order is open/active with pending deliveries.</summary>
        Aberto,

        /// <summary>Order has been partially delivered.</summary>
        ParcialmenteEntregue,

        /// <summary>Order has been fully delivered.</summary>
        Entregue,

        /// <summary>Order was cancelled — balance returned to budget.</summary>
        Cancelado,

        /// <summary>Open balance was suppressed — remaining balance returned to budget.</summary>
        Suprimido
    }

    /// <summary>
    /// Represents a purchase order (pedido de compra) linked to a budget (orçamento).
    /// </summary>
    public class Pedido
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Numero { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public DateTime DataEmissao { get; set; } = DateTime.Now;
        public StatusPedido Status { get; set; } = StatusPedido.Aberto;

        /// <summary>Reference to the budget this order is linked to.</summary>
        public string OrcamentoId { get; set; } = string.Empty;

        /// <summary>Line items of this order.</summary>
        public List<PedidoItem> Itens { get; set; } = new List<PedidoItem>();

        /// <summary>Total ordered value across all items.</summary>
        public decimal ValorTotalPedido => Itens.Sum(i => i.ValorPedido);

        /// <summary>Total delivered value across all items.</summary>
        public decimal ValorTotalEntregue => Itens.Sum(i => i.ValorEntregue);

        /// <summary>Total open balance across all items.</summary>
        public decimal SaldoTotalEmAberto => Itens.Sum(i => i.SaldoEmAberto);

        /// <summary>Whether this order has any open balance.</summary>
        public bool TemSaldoAberto => SaldoTotalEmAberto > 0;

        /// <summary>
        /// Retrieves only the items that have open balances.
        /// </summary>
        public List<PedidoItem> ItensComSaldoAberto =>
            Itens.Where(i => i.TemSaldoAberto).ToList();

        public override string ToString() =>
            $"Pedido {Numero}: Status={Status}, Total={ValorTotalPedido:C}, Saldo Aberto={SaldoTotalEmAberto:C}";
    }
}
