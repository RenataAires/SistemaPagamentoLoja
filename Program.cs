using System;
using System.Collections.Generic;

namespace SistemaPagamentoLoja
{
    internal class Program
    {
        // Lista em memória para guardar as vendas enquanto o programa estiver rodando
        private static List<Venda> listaVendas = new List<Venda>();

        static void Main(string[] args)
        {
            int opcao = -1;

            do
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine("       SISTEMA DE VENDAS        ");
                Console.WriteLine("================================");
                Console.WriteLine("1 - Cadastrar venda");
                Console.WriteLine("2 - Listar vendas");
                Console.WriteLine("3 - Realizar pagamento");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("================================");
                Console.Write("Escolha uma opção: ");

                if (int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine();
                    switch (opcao)
                    {
                        case 1:
                            CadastrarVenda();
                            break;
                        case 2:
                            ListarVendas();
                            break;
                        case 3:
                            RealizarPagamento();
                            break;
                        case 0:
                            Console.WriteLine("Saindo do sistema...");
                            break;
                        default:
                            Console.WriteLine("Opção inválida! Tente novamente.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Por favor, digite um número válido!");
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcao != 0);
        }

        // --- MÉTODOS AUXILIARES ---

        private static void CadastrarVenda()
        {
            Console.WriteLine("--- CADASTRO DE VENDA ---");

            Console.Write("Número da venda: ");
            int numero = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Nome do cliente: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("CPF do cliente: ");
            string cpf = Console.ReadLine() ?? "";

            Console.Write("Valor da compra: ");
            decimal valor = decimal.Parse(Console.ReadLine() ?? "");

            // Instancia o cliente usando o construtor (que exige Nome e CPF)
            Cliente cliente = new Cliente(nome, cpf);

            // Instancia a venda (que começa como Pendente)
            Venda novaVenda = new Venda(numero, cliente, valor);

            // Adiciona a nova venda na nossa lista em memória
            listaVendas.Add(novaVenda);

            Console.WriteLine("\nVenda cadastrada com sucesso!");
            Console.WriteLine($"Situação: {novaVenda.Situacao}");
        }

        private static void ListarVendas()
        {
            Console.WriteLine("--- LISTAGEM DE VENDAS ---");

            if (listaVendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda cadastrada até o momento.");
                return;
            }

            foreach (var venda in listaVendas)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Venda: {venda.Numero}");
                Console.WriteLine($"Cliente: {venda.Cliente.Nome}");
                Console.WriteLine($"Valor original: R$ {venda.ValorCompra:F2}");
                Console.WriteLine($"Situação: {venda.Situacao}");

                // Exibe detalhes do pagamento caso a venda já esteja paga
                if (venda.Situacao == "Pago")
                {
                    Console.WriteLine($"Forma de pagamento: {venda.FormaPagamento.GetType().Name.Replace("Pagamento", "")}");
                    Console.WriteLine($"Valor final: R$ {venda.ValorFinal:F2}");
                }
            }
        }

        private static void RealizarPagamento()
        {
            Console.WriteLine("--- REALIZAR PAGAMENTO ---");

            Console.Write("Informe o número da venda: ");
            int numeroVenda = int.Parse(Console.ReadLine());

            // Busca a venda na lista pelo número
            Venda vendaEncontrada = listaVendas.Find(v => v.Numero == numeroVenda);

            if (vendaEncontrada == null)
            {
                Console.WriteLine("Venda não encontrada!");
                return;
            }

            if (vendaEncontrada.Situacao == "Pago")
            {
                Console.WriteLine("Esta venda já foi paga anteriormente!");
                return;
            }

            Console.WriteLine($"\nValor original da venda: R$ {vendaEncontrada.ValorCompra:F2}");
            Console.WriteLine("Escolha a forma de pagamento:");
            Console.WriteLine("1 - PIX");
            Console.WriteLine("2 - Cartão de crédito");
            Console.WriteLine("3 - Dinheiro");
            Console.Write("Opção: ");

            int opcaoPagamento = int.Parse(Console.ReadLine());

            // POLIMORFISMO: Criamos a variável do tipo genérico (FormaPagamento)
            FormaPagamento formaPagamento = null;

            switch (opcaoPagamento)
            {
                case 1:
                    formaPagamento = new PagamentoPix();
                    break;
                case 2:
                    formaPagamento = new PagamentoCartao();
                    break;
                case 3:
                    formaPagamento = new PagamentoDinheiro();
                    break;
                default:
                    Console.WriteLine("Forma de pagamento inválida!");
                    return;
            }

            // O método RealizarPagamento recebe qualquer FormaPagamento
            // e executa o cálculo correto sem precisar de 'if' para checar o tipo!
            vendaEncontrada.RealizarPagamento(formaPagamento);

            Console.WriteLine("\n--- RESUMO DO PAGAMENTO ---");
            Console.WriteLine($"Valor original: R$ {vendaEncontrada.ValorCompra:F2}");
            Console.WriteLine($"Valor final: R$ {vendaEncontrada.ValorFinal:F2}");
            Console.WriteLine("Pagamento realizado com sucesso.");
        }
    }
}