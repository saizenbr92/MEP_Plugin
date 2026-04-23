using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using MEP_Plugin.Models;
using MEP_Plugin.Services;

namespace Calculations.Tests
{
    public class BudgetSuppressionTests
    {
        private readonly BudgetSuppressionService _service = new BudgetSuppressionService();

        #region Helper Methods

        private Orcamento CriarOrcamento(string id = "ORC-001", decimal total = 100000m, decimal comprometido = 50000m)
        {
            return new Orcamento
            {
                Id = id,
                Codigo = $"ORC-2024-{id}",
                Descricao = "Orçamento Teste",
                ValorTotal = total,
                ValorComprometido = comprometido
            };
        }

        private Pedido CriarPedidoComSaldo(
            string numero = "PED-001",
            string orcamentoId = "ORC-001",
            double qtdPedida = 100,
            double qtdEntregue = 60,
            decimal precoUnit = 10m)
        {
            return new Pedido
            {
                Numero = numero,
                Fornecedor = "Fornecedor Teste",
                OrcamentoId = orcamentoId,
                Status = StatusPedido.Aberto,
                Itens = new List<PedidoItem>
                {
                    new PedidoItem
                    {
                        Codigo = "ITEM-001",
                        Descricao = "Item Teste",
                        Unidade = "un",
                        QuantidadePedida = qtdPedida,
                        QuantidadeEntregue = qtdEntregue,
                        PrecoUnitario = precoUnit
                    }
                }
            };
        }

        private Pedido CriarPedidoSemSaldo(string numero = "PED-FULL")
        {
            return new Pedido
            {
                Numero = numero,
                Fornecedor = "Fornecedor Teste",
                OrcamentoId = "ORC-001",
                Status = StatusPedido.Entregue,
                Itens = new List<PedidoItem>
                {
                    new PedidoItem
                    {
                        Codigo = "ITEM-002",
                        Descricao = "Item Entregue",
                        Unidade = "un",
                        QuantidadePedida = 50,
                        QuantidadeEntregue = 50,
                        PrecoUnitario = 20m
                    }
                }
            };
        }

        #endregion

        #region Orcamento Model Tests

        [Fact]
        public void Orcamento_SaldoDisponivel_CalculaCorretamente()
        {
            var orc = CriarOrcamento(total: 100000m, comprometido: 40000m);
            Assert.Equal(60000m, orc.SaldoDisponivel);
        }

        [Fact]
        public void Orcamento_RetornarSaldo_DiminuiComprometido()
        {
            var orc = CriarOrcamento(total: 100000m, comprometido: 40000m);
            orc.RetornarSaldo(10000m);
            Assert.Equal(30000m, orc.ValorComprometido);
            Assert.Equal(70000m, orc.SaldoDisponivel);
        }

        [Fact]
        public void Orcamento_RetornarSaldo_ValorNegativo_LancaExcecao()
        {
            var orc = CriarOrcamento();
            Assert.Throws<ArgumentException>(() => orc.RetornarSaldo(-100m));
        }

        [Fact]
        public void Orcamento_RetornarSaldo_ExcedeComprometido_LancaExcecao()
        {
            var orc = CriarOrcamento(comprometido: 5000m);
            Assert.Throws<InvalidOperationException>(() => orc.RetornarSaldo(10000m));
        }

        [Fact]
        public void Orcamento_ComprometerSaldo_AumentaComprometido()
        {
            var orc = CriarOrcamento(total: 100000m, comprometido: 40000m);
            orc.ComprometerSaldo(10000m);
            Assert.Equal(50000m, orc.ValorComprometido);
        }

        [Fact]
        public void Orcamento_ComprometerSaldo_SaldoInsuficiente_LancaExcecao()
        {
            var orc = CriarOrcamento(total: 100000m, comprometido: 95000m);
            Assert.Throws<InvalidOperationException>(() => orc.ComprometerSaldo(10000m));
        }

        #endregion

        #region PedidoItem Model Tests

        [Fact]
        public void PedidoItem_SaldoEmAberto_CalculaCorretamente()
        {
            var item = new PedidoItem
            {
                QuantidadePedida = 100,
                QuantidadeEntregue = 60,
                PrecoUnitario = 10m
            };

            Assert.Equal(400m, item.SaldoEmAberto); // (100-60) * 10
            Assert.Equal(40, item.QuantidadeSaldo);
            Assert.True(item.TemSaldoAberto);
        }

        [Fact]
        public void PedidoItem_SemSaldo_QuandoTudoEntregue()
        {
            var item = new PedidoItem
            {
                QuantidadePedida = 50,
                QuantidadeEntregue = 50,
                PrecoUnitario = 20m
            };

            Assert.Equal(0m, item.SaldoEmAberto);
            Assert.Equal(0, item.QuantidadeSaldo);
            Assert.False(item.TemSaldoAberto);
        }

        #endregion

        #region Pedido Model Tests

        [Fact]
        public void Pedido_SaldoTotalEmAberto_SomaItens()
        {
            var pedido = new Pedido
            {
                Itens = new List<PedidoItem>
                {
                    new PedidoItem { QuantidadePedida = 100, QuantidadeEntregue = 60, PrecoUnitario = 10m },
                    new PedidoItem { QuantidadePedida = 50, QuantidadeEntregue = 30, PrecoUnitario = 20m }
                }
            };

            // (100-60)*10 + (50-30)*20 = 400 + 400 = 800
            Assert.Equal(800m, pedido.SaldoTotalEmAberto);
            Assert.True(pedido.TemSaldoAberto);
        }

        [Fact]
        public void Pedido_ItensComSaldoAberto_RetornaApenasComSaldo()
        {
            var pedido = new Pedido
            {
                Itens = new List<PedidoItem>
                {
                    new PedidoItem { QuantidadePedida = 100, QuantidadeEntregue = 60, PrecoUnitario = 10m },
                    new PedidoItem { QuantidadePedida = 50, QuantidadeEntregue = 50, PrecoUnitario = 20m }, // Fully delivered
                    new PedidoItem { QuantidadePedida = 30, QuantidadeEntregue = 10, PrecoUnitario = 5m }
                }
            };

            var itensComSaldo = pedido.ItensComSaldoAberto;
            Assert.Equal(2, itensComSaldo.Count);
        }

        #endregion

        #region AnalisarPedidosComSaldoAberto Tests

        [Fact]
        public void AnalisarPedidos_RetornaApenasPedidosComSaldo()
        {
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001"),
                CriarPedidoSemSaldo("PED-002"),
                CriarPedidoComSaldo("PED-003", qtdPedida: 200, qtdEntregue: 100, precoUnit: 5m)
            };

            var resultado = _service.AnalisarPedidosComSaldoAberto(pedidos);

            Assert.Equal(2, resultado.Count);
            Assert.DoesNotContain(resultado, p => p.Numero == "PED-002");
        }

        [Fact]
        public void AnalisarPedidos_ExcluiPedidosCancelados()
        {
            var pedidoCancelado = CriarPedidoComSaldo("PED-CANCEL");
            pedidoCancelado.Status = StatusPedido.Cancelado;

            var pedidos = new List<Pedido> { pedidoCancelado, CriarPedidoComSaldo("PED-OPEN") };
            var resultado = _service.AnalisarPedidosComSaldoAberto(pedidos);

            Assert.Single(resultado);
            Assert.Equal("PED-OPEN", resultado[0].Numero);
        }

        [Fact]
        public void AnalisarPedidos_ExcluiPedidosJaSuprimidos()
        {
            var pedidoSuprimido = CriarPedidoComSaldo("PED-SUP");
            pedidoSuprimido.Status = StatusPedido.Suprimido;

            var pedidos = new List<Pedido> { pedidoSuprimido };
            var resultado = _service.AnalisarPedidosComSaldoAberto(pedidos);

            Assert.Empty(resultado);
        }

        [Fact]
        public void AnalisarPedidos_OrdenaDecrescentePorSaldo()
        {
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-SMALL", qtdPedida: 10, qtdEntregue: 5, precoUnit: 10m),    // saldo = 50
                CriarPedidoComSaldo("PED-BIG", qtdPedida: 100, qtdEntregue: 10, precoUnit: 100m),   // saldo = 9000
                CriarPedidoComSaldo("PED-MEDIUM", qtdPedida: 50, qtdEntregue: 20, precoUnit: 20m)   // saldo = 600
            };

            var resultado = _service.AnalisarPedidosComSaldoAberto(pedidos);

            Assert.Equal("PED-BIG", resultado[0].Numero);
            Assert.Equal("PED-MEDIUM", resultado[1].Numero);
            Assert.Equal("PED-SMALL", resultado[2].Numero);
        }

        [Fact]
        public void AnalisarPedidos_ListaVazia_RetornaVazio()
        {
            var resultado = _service.AnalisarPedidosComSaldoAberto(new List<Pedido>());
            Assert.Empty(resultado);
        }

        [Fact]
        public void AnalisarPedidos_NuloLancaExcecao()
        {
            Assert.Throws<ArgumentNullException>(() => _service.AnalisarPedidosComSaldoAberto(null!));
        }

        #endregion

        #region CalcularSaldoTotalAberto Tests

        [Fact]
        public void CalcularSaldoTotalAberto_SomaTodosSaldos()
        {
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001", qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m), // saldo = 400
                CriarPedidoComSaldo("PED-002", qtdPedida: 50, qtdEntregue: 20, precoUnit: 20m),  // saldo = 600
                CriarPedidoSemSaldo("PED-003") // saldo = 0
            };

            var total = _service.CalcularSaldoTotalAberto(pedidos);
            Assert.Equal(1000m, total);
        }

        #endregion

        #region SuprimirSaldoPedido Tests

        [Fact]
        public void SuprimirSaldo_Sucesso_RetornaSaldoAoOrcamento()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedido = CriarPedidoComSaldo(orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m);
            // Saldo em aberto = (100-60) * 10 = 400

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.True(resultado.Sucesso);
            Assert.Equal(400m, resultado.SaldoSuprimido);
            Assert.Equal(400m, resultado.SaldoRetornadoOrcamento);
            Assert.Equal(49600m, orc.ValorComprometido); // 50000 - 400
        }

        [Fact]
        public void SuprimirSaldo_AtualizaStatusParaParcialmenteEntregue()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedido = CriarPedidoComSaldo(orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m);

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.Equal(StatusPedido.ParcialmenteEntregue, pedido.Status);
            Assert.Equal(StatusPedido.ParcialmenteEntregue, resultado.NovoStatus);
        }

        [Fact]
        public void SuprimirSaldo_SemEntregas_StatusSuprimido()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedido = CriarPedidoComSaldo(orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 0, precoUnit: 10m);

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.True(resultado.Sucesso);
            Assert.Equal(StatusPedido.Suprimido, pedido.Status);
        }

        [Fact]
        public void SuprimirSaldo_ZeraQuantidadePedidaParaEntregue()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedido = CriarPedidoComSaldo(orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m);

            _service.SuprimirSaldoPedido(pedido, orc);

            // After suppression, ordered qty should equal delivered qty
            Assert.All(pedido.Itens, item =>
                Assert.Equal(item.QuantidadeEntregue, item.QuantidadePedida));
        }

        [Fact]
        public void SuprimirSaldo_SemSaldoAberto_RetornaFalha()
        {
            var orc = CriarOrcamento();
            var pedido = CriarPedidoSemSaldo();
            pedido.OrcamentoId = orc.Id;

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.False(resultado.Sucesso);
            Assert.Contains("não possui saldo em aberto", resultado.Mensagem);
        }

        [Fact]
        public void SuprimirSaldo_PedidoCancelado_RetornaFalha()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedido = CriarPedidoComSaldo(orcamentoId: orc.Id);
            pedido.Status = StatusPedido.Cancelado;

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.False(resultado.Sucesso);
            Assert.Contains("Cancelado", resultado.Mensagem);
        }

        [Fact]
        public void SuprimirSaldo_OrcamentoIncorreto_RetornaFalha()
        {
            var orc = CriarOrcamento(id: "ORC-WRONG");
            var pedido = CriarPedidoComSaldo(orcamentoId: "ORC-001"); // Different from orc.Id

            var resultado = _service.SuprimirSaldoPedido(pedido, orc);

            Assert.False(resultado.Sucesso);
            Assert.Contains("não pertence ao orçamento", resultado.Mensagem);
        }

        [Fact]
        public void SuprimirSaldo_PedidoNulo_LancaExcecao()
        {
            var orc = CriarOrcamento();
            Assert.Throws<ArgumentNullException>(() => _service.SuprimirSaldoPedido(null!, orc));
        }

        [Fact]
        public void SuprimirSaldo_OrcamentoNulo_LancaExcecao()
        {
            var pedido = CriarPedidoComSaldo();
            Assert.Throws<ArgumentNullException>(() => _service.SuprimirSaldoPedido(pedido, null!));
        }

        #endregion

        #region SuprimirTodosSaldosAbertos Tests

        [Fact]
        public void SuprimirTodos_ProcessaTodosPedidosComSaldo()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001", orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m),
                CriarPedidoComSaldo("PED-002", orcamentoId: orc.Id, qtdPedida: 50, qtdEntregue: 20, precoUnit: 20m),
                CriarPedidoSemSaldo("PED-003")
            };

            var orcamentos = new Dictionary<string, Orcamento> { { orc.Id, orc } };
            var resultados = _service.SuprimirTodosSaldosAbertos(pedidos, orcamentos);

            Assert.Equal(2, resultados.Count);
            Assert.All(resultados, r => Assert.True(r.Sucesso));
        }

        [Fact]
        public void SuprimirTodos_RetornaSaldoAcumuladoAoOrcamento()
        {
            var orc = CriarOrcamento(comprometido: 50000m);
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001", orcamentoId: orc.Id, qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m), // saldo = 400
                CriarPedidoComSaldo("PED-002", orcamentoId: orc.Id, qtdPedida: 50, qtdEntregue: 20, precoUnit: 20m)   // saldo = 600
            };

            var orcamentos = new Dictionary<string, Orcamento> { { orc.Id, orc } };
            _service.SuprimirTodosSaldosAbertos(pedidos, orcamentos);

            Assert.Equal(49000m, orc.ValorComprometido); // 50000 - 400 - 600
        }

        [Fact]
        public void SuprimirTodos_OrcamentoNaoEncontrado_RetornaFalha()
        {
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001", orcamentoId: "ORC-INEXISTENTE")
            };

            var orcamentos = new Dictionary<string, Orcamento>();
            var resultados = _service.SuprimirTodosSaldosAbertos(pedidos, orcamentos);

            Assert.Single(resultados);
            Assert.False(resultados[0].Sucesso);
            Assert.Contains("Orçamento não encontrado", resultados[0].Mensagem);
        }

        #endregion

        #region GerarResumo Tests

        [Fact]
        public void GerarResumo_CalculaTotaisCorretamente()
        {
            var pedidos = new List<Pedido>
            {
                CriarPedidoComSaldo("PED-001", qtdPedida: 100, qtdEntregue: 60, precoUnit: 10m), // pedido=1000, entregue=600, saldo=400
                CriarPedidoComSaldo("PED-002", qtdPedida: 50, qtdEntregue: 20, precoUnit: 20m),  // pedido=1000, entregue=400, saldo=600
                CriarPedidoSemSaldo("PED-003") // pedido=1000, entregue=1000, saldo=0
            };

            var resumo = _service.GerarResumo(pedidos);

            Assert.Equal(3, resumo.TotalPedidosAnalisados);
            Assert.Equal(2, resumo.TotalPedidosComSaldo);
            Assert.Equal(1000m, resumo.ValorTotalSaldoAberto);
            Assert.Equal(2000m, resumo.ValorTotalPedidos);
            Assert.Equal(1000m, resumo.ValorTotalEntregue);
        }

        #endregion

        #region Integration / End-to-End Tests

        [Fact]
        public void IntegrationTest_FluxoCompletoDeSupressao()
        {
            // Arrange: Create a budget and orders
            var orcamento = new Orcamento
            {
                Id = "ORC-INT",
                Codigo = "ORC-2024-INT",
                Descricao = "Orçamento Integração",
                ValorTotal = 200000m,
                ValorComprometido = 120000m
            };

            var pedidos = new List<Pedido>
            {
                new Pedido
                {
                    Numero = "PED-INT-001",
                    Fornecedor = "Tigre S.A.",
                    OrcamentoId = orcamento.Id,
                    Status = StatusPedido.Aberto,
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "T1", Descricao = "Tubo PVC DN50", Unidade = "m", QuantidadePedida = 100, QuantidadeEntregue = 70, PrecoUnitario = 25m },
                        new PedidoItem { Codigo = "T2", Descricao = "Joelho 90°", Unidade = "un", QuantidadePedida = 40, QuantidadeEntregue = 40, PrecoUnitario = 8m }
                    }
                },
                new Pedido
                {
                    Numero = "PED-INT-002",
                    Fornecedor = "Amanco",
                    OrcamentoId = orcamento.Id,
                    Status = StatusPedido.Aberto,
                    Itens = new List<PedidoItem>
                    {
                        new PedidoItem { Codigo = "T3", Descricao = "Tubo PVC DN100", Unidade = "m", QuantidadePedida = 200, QuantidadeEntregue = 0, PrecoUnitario = 45m }
                    }
                }
            };

            var orcamentos = new Dictionary<string, Orcamento> { { orcamento.Id, orcamento } };

            // Act: Analyze
            var resumo = _service.GerarResumo(pedidos);
            Assert.Equal(2, resumo.TotalPedidosComSaldo);

            // PED-INT-001: saldo = (100-70)*25 + (40-40)*8 = 750
            // PED-INT-002: saldo = (200-0)*45 = 9000
            Assert.Equal(9750m, resumo.ValorTotalSaldoAberto);

            // Act: Suppress all
            var resultados = _service.SuprimirTodosSaldosAbertos(pedidos, orcamentos);

            // Assert
            Assert.Equal(2, resultados.Count);
            Assert.All(resultados, r => Assert.True(r.Sucesso));

            // Budget should have returned 9750
            Assert.Equal(110250m, orcamento.ValorComprometido); // 120000 - 9750
            Assert.Equal(89750m, orcamento.SaldoDisponivel); // 200000 - 110250

            // PED-INT-001 had deliveries, so ParcialmenteEntregue
            Assert.Equal(StatusPedido.ParcialmenteEntregue, pedidos[0].Status);

            // PED-INT-002 had zero deliveries, so Suprimido
            Assert.Equal(StatusPedido.Suprimido, pedidos[1].Status);

            // After suppression, no more open balances
            Assert.False(pedidos[0].TemSaldoAberto);
            Assert.False(pedidos[1].TemSaldoAberto);
        }

        #endregion
    }
}
