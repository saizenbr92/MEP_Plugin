using System;

namespace MEP_Plugin.Models
{
    /// <summary>
    /// Result of a balance suppression operation on a single order.
    /// </summary>
    public class SupressaoResultado
    {
        public string PedidoNumero { get; set; } = string.Empty;
        public string OrcamentoCodigo { get; set; } = string.Empty;
        public decimal SaldoSuprimido { get; set; }
        public decimal SaldoRetornadoOrcamento { get; set; }
        public StatusPedido NovoStatus { get; set; }
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public DateTime DataSupressao { get; set; } = DateTime.Now;

        public override string ToString() =>
            $"Pedido {PedidoNumero}: Suprimido={SaldoSuprimido:C}, Retornado ao Orçamento {OrcamentoCodigo}={SaldoRetornadoOrcamento:C} [{(Sucesso ? "OK" : "ERRO")}]";
    }
}
