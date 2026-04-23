using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using MEP_Plugin.Models;
using MEP_Plugin.Services;
using MEP_Plugin.UI.Shared;

namespace MEP_Plugin.UI
{
    /// <summary>
    /// View-model item representing an order with open balance for display in the UI.
    /// </summary>
    public class PedidoSaldoItem : BaseViewModel
    {
        public string Numero { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string OrcamentoCodigo { get; set; } = string.Empty;
        public StatusPedido Status { get; set; }
        public decimal ValorTotalPedido { get; set; }
        public decimal ValorTotalEntregue { get; set; }
        public decimal SaldoEmAberto { get; set; }
        public int QtdItensComSaldo { get; set; }
        public DateTime DataEmissao { get; set; }

        private bool _selecionado;
        public bool Selecionado
        {
            get => _selecionado;
            set => SetProperty(ref _selecionado, value);
        }

        /// <summary>Reference to the original order object.</summary>
        public Pedido PedidoOriginal { get; set; } = null!;
    }

    /// <summary>
    /// View model for the Order Balance suppression window.
    /// Displays orders with open balances and allows batch suppression.
    /// </summary>
    public class OrderBalanceViewModel : BaseViewModel
    {
        private readonly BudgetSuppressionService _service;
        private readonly Dictionary<string, Orcamento> _orcamentos;
        private readonly List<Pedido> _pedidos;

        public ObservableCollection<PedidoSaldoItem> PedidosComSaldo { get; } = new ObservableCollection<PedidoSaldoItem>();
        public ObservableCollection<SupressaoResultado> Resultados { get; } = new ObservableCollection<SupressaoResultado>();

        private string _resumoTexto = string.Empty;
        public string ResumoTexto
        {
            get => _resumoTexto;
            set => SetProperty(ref _resumoTexto, value);
        }

        private decimal _totalSaldoAberto;
        public decimal TotalSaldoAberto
        {
            get => _totalSaldoAberto;
            set => SetProperty(ref _totalSaldoAberto, value);
        }

        private int _totalPedidosComSaldo;
        public int TotalPedidosComSaldo
        {
            get => _totalPedidosComSaldo;
            set => SetProperty(ref _totalPedidosComSaldo, value);
        }

        private bool _supressaoRealizada;
        public bool SupressaoRealizada
        {
            get => _supressaoRealizada;
            set => SetProperty(ref _supressaoRealizada, value);
        }

        public RelayCommand SuprimirSelecionadosCommand { get; }
        public RelayCommand SuprimirTodosCommand { get; }
        public RelayCommand SelecionarTodosCommand { get; }

        public OrderBalanceViewModel(
            BudgetSuppressionService service,
            List<Pedido> pedidos,
            Dictionary<string, Orcamento> orcamentos)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _pedidos = pedidos ?? throw new ArgumentNullException(nameof(pedidos));
            _orcamentos = orcamentos ?? throw new ArgumentNullException(nameof(orcamentos));

            SuprimirSelecionadosCommand = new RelayCommand(_ => SuprimirSelecionados());
            SuprimirTodosCommand = new RelayCommand(_ => SuprimirTodos());
            SelecionarTodosCommand = new RelayCommand(_ => SelecionarTodos());

            CarregarDados();
        }

        /// <summary>
        /// Loads and analyzes all orders, populating the view with those that have open balances.
        /// </summary>
        public void CarregarDados()
        {
            PedidosComSaldo.Clear();
            Resultados.Clear();
            SupressaoRealizada = false;

            var resumo = _service.GerarResumo(_pedidos);

            foreach (var pedido in resumo.PedidosComSaldo)
            {
                var orcCodigo = _orcamentos.TryGetValue(pedido.OrcamentoId, out var orc)
                    ? orc.Codigo
                    : "N/A";

                PedidosComSaldo.Add(new PedidoSaldoItem
                {
                    Numero = pedido.Numero,
                    Fornecedor = pedido.Fornecedor,
                    OrcamentoCodigo = orcCodigo,
                    Status = pedido.Status,
                    ValorTotalPedido = pedido.ValorTotalPedido,
                    ValorTotalEntregue = pedido.ValorTotalEntregue,
                    SaldoEmAberto = pedido.SaldoTotalEmAberto,
                    QtdItensComSaldo = pedido.ItensComSaldoAberto.Count,
                    DataEmissao = pedido.DataEmissao,
                    Selecionado = false,
                    PedidoOriginal = pedido
                });
            }

            TotalSaldoAberto = resumo.ValorTotalSaldoAberto;
            TotalPedidosComSaldo = resumo.TotalPedidosComSaldo;
            ResumoTexto = $"{resumo.TotalPedidosComSaldo} pedido(s) com saldo em aberto. " +
                          $"Valor total: {resumo.ValorTotalSaldoAberto:C}. " +
                          $"Total pedidos analisados: {resumo.TotalPedidosAnalisados}.";
        }

        /// <summary>
        /// Selects/deselects all items in the list.
        /// </summary>
        private void SelecionarTodos()
        {
            bool allSelected = PedidosComSaldo.All(p => p.Selecionado);
            foreach (var item in PedidosComSaldo)
            {
                item.Selecionado = !allSelected;
            }
        }

        /// <summary>
        /// Suppresses only the selected orders.
        /// </summary>
        private void SuprimirSelecionados()
        {
            var selecionados = PedidosComSaldo.Where(p => p.Selecionado).ToList();
            if (!selecionados.Any())
            {
                ResumoTexto = "Nenhum pedido selecionado para supressão.";
                return;
            }

            Resultados.Clear();
            foreach (var item in selecionados)
            {
                if (_orcamentos.TryGetValue(item.PedidoOriginal.OrcamentoId, out var orcamento))
                {
                    var resultado = _service.SuprimirSaldoPedido(item.PedidoOriginal, orcamento);
                    Resultados.Add(resultado);
                }
                else
                {
                    Resultados.Add(new SupressaoResultado
                    {
                        PedidoNumero = item.Numero,
                        Sucesso = false,
                        Mensagem = $"Orçamento não encontrado para o pedido {item.Numero}."
                    });
                }
            }

            SupressaoRealizada = true;
            AtualizarResumoAposSupressao();
        }

        /// <summary>
        /// Suppresses all orders with open balances.
        /// </summary>
        private void SuprimirTodos()
        {
            Resultados.Clear();
            var resultados = _service.SuprimirTodosSaldosAbertos(_pedidos, _orcamentos);
            foreach (var r in resultados)
            {
                Resultados.Add(r);
            }

            SupressaoRealizada = true;
            AtualizarResumoAposSupressao();
        }

        private void AtualizarResumoAposSupressao()
        {
            var sucessos = Resultados.Count(r => r.Sucesso);
            var totalSuprimido = Resultados.Where(r => r.Sucesso).Sum(r => r.SaldoSuprimido);

            ResumoTexto = $"Supressão concluída: {sucessos}/{Resultados.Count} pedido(s) processados. " +
                          $"Valor total suprimido e retornado ao orçamento: {totalSuprimido:C}.";

            // Reload the list to reflect updated statuses
            CarregarDados();
            SupressaoRealizada = true;
        }
    }

    /// <summary>
    /// Window for displaying and managing orders with open balances.
    /// </summary>
    public class OrderBalanceWindow : Window
    {
        public OrderBalanceWindow(OrderBalanceViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.Title = "Supressão de Saldo em Aberto - Pedidos";
            this.Width = 900;
            this.Height = 600;
        }
    }
}
