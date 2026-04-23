using System;

namespace MEP_Plugin.Models
{
    /// <summary>
    /// Represents a budget (orçamento) that holds the total approved amount
    /// and tracks how much has been committed to orders.
    /// </summary>
    public class Orcamento
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Codigo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; } = DateTime.Now;

        /// <summary>Total approved budget value.</summary>
        public decimal ValorTotal { get; set; }

        /// <summary>Amount already committed to orders.</summary>
        public decimal ValorComprometido { get; set; }

        /// <summary>Available balance = Total - Committed.</summary>
        public decimal SaldoDisponivel => ValorTotal - ValorComprometido;

        /// <summary>
        /// Returns a specified amount back to the available budget
        /// by reducing the committed value.
        /// </summary>
        public void RetornarSaldo(decimal valor)
        {
            if (valor < 0)
                throw new ArgumentException("O valor a retornar não pode ser negativo.", nameof(valor));

            if (valor > ValorComprometido)
                throw new InvalidOperationException(
                    $"O valor a retornar ({valor:C}) excede o valor comprometido ({ValorComprometido:C}).");

            ValorComprometido -= valor;
        }

        /// <summary>
        /// Commits a specified amount from the budget to an order.
        /// </summary>
        public void ComprometerSaldo(decimal valor)
        {
            if (valor < 0)
                throw new ArgumentException("O valor a comprometer não pode ser negativo.", nameof(valor));

            if (valor > SaldoDisponivel)
                throw new InvalidOperationException(
                    $"Saldo insuficiente. Disponível: {SaldoDisponivel:C}, Solicitado: {valor:C}.");

            ValorComprometido += valor;
        }

        public override string ToString() =>
            $"Orçamento {Codigo}: Total={ValorTotal:C}, Comprometido={ValorComprometido:C}, Disponível={SaldoDisponivel:C}";
    }
}
