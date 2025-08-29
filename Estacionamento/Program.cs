using System;
using EstacionamentoApp.Models;

namespace EstacionamentoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Preço inicial:");
            decimal precoInicial;
            while (!decimal.TryParse(Console.ReadLine() ?? string.Empty, out precoInicial) || precoInicial < 0)
            {
                Console.WriteLine("Valor inválido. Digite novamente:");
            }

            Console.WriteLine("Preço por hora:");
            decimal precoPorHora;
            while (!decimal.TryParse(Console.ReadLine() ?? string.Empty, out precoPorHora) || precoPorHora < 0)
            {
                Console.WriteLine("Valor inválido. Digite novamente:");
            }

            var estacionamento = new Estacionamento(precoInicial, precoPorHora);
            bool exibirMenu = true;

            while (exibirMenu)
            {
                Console.WriteLine();
                Console.WriteLine("Selecione uma opção:");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos");
                Console.WriteLine("4 - Encerrar");

                string opcao = (Console.ReadLine() ?? string.Empty).Trim();
                switch (opcao)
                {
                    case "1":
                        Console.WriteLine("Digite a placa do veículo para estacionar:");
                        string placaAdd = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
                        if (string.IsNullOrWhiteSpace(placaAdd))
                        {
                            Console.WriteLine("Placa inválida.");
                            break;
                        }
                        estacionamento.AdicionarVeiculo(placaAdd);
                        Console.WriteLine("Veículo cadastrado.");
                        break;

                    case "2":
                        Console.WriteLine("Digite a placa do veículo para remover:");
                        string placaRem = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
                        if (!estacionamento.Contem(placaRem))
                        {
                            Console.WriteLine("Veículo não encontrado.");
                            break;
                        }
                        Console.WriteLine("Digite a quantidade de horas:");
                        int horas;
                        if (!int.TryParse(Console.ReadLine() ?? string.Empty, out horas) || horas < 0)
                        {
                            Console.WriteLine("Quantidade inválida.");
                            break;
                        }
                        decimal valor = estacionamento.RemoverVeiculo(placaRem, horas);
                        Console.WriteLine($"Valor a pagar: R$ {valor:0.00}");
                        break;

                    case "3":
                        var lista = estacionamento.ListarVeiculos();
                        if (lista.Count == 0)
                        {
                            Console.WriteLine("Não há veículos estacionados.");
                        }
                        else
                        {
                            Console.WriteLine("Veículos estacionados:");
                            foreach (var veiculo in lista)
                            {
                                Console.WriteLine(veiculo);
                            }
                        }
                        break;

                    case "4":
                        exibirMenu = false;
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
    }
}
