using System;

namespace MEP_Plugin.Models
{
    /// <summary>
    /// Represents a single line item within an order (pedido).
    /// Tracks the ordered quantity/value vs. what was actually delivered/used.
    /// </summary>
    public class PedidoItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Codigo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;

        /// <summary>Quantity originally ordered.</summary>
        public double QuantidadePedida { get; set; }

        /// <summary>Quantity actually delivered/received.</summary>
        public double QuantidadeEntregue { get; set; }

        /// <summary>Unit price.</summary>
        public decimal PrecoUnitario { get; set; }

        /// <summary>Total ordered value = Qty ordered * Unit price.</summary>
        public decimal ValorPedido => (decimal)QuantidadePedida * PrecoUnitario;

        /// <summary>Delivered value = Qty delivered * Unit price.</summary>
        public decimal ValorEntregue => (decimal)QuantidadeEntregue * PrecoUnitario;

        /// <summary>Open balance = Order value - Delivered value.</summary>
        public decimal SaldoEmAberto => ValorPedido - ValorEntregue;

        /// <summary>Remaining quantity not yet delivered.</summary>
        public double QuantidadeSaldo => QuantidadePedida - QuantidadeEntregue;

        /// <summary>Whether this item has an open balance.</summary>
        public bool TemSaldoAberto => SaldoEmAberto > 0;

        public override string ToString() =>
            $"{Codigo} - {Descricao}: Pedido={ValorPedido:C}, Entregue={ValorEntregue:C}, Saldo={SaldoEmAberto:C}";
    }
}
