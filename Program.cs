
using System;
using System.Collections.Generic;

class Estacionamento
{
    private decimal precoInicial;
    private decimal precoPorHora;
    private List<string> veiculos = new();

    public Estacionamento(decimal inicial, decimal hora)
    {
        precoInicial = inicial;
        precoPorHora = hora;
    }

    public void AdicionarVeiculo()
    {
        Console.Write("Digite a placa: ");
        string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(placa) || veiculos.Contains(placa))
        {
            Console.WriteLine("Placa inválida ou já cadastrada.");
            return;
        }

        veiculos.Add(placa);
        Console.WriteLine("Veículo cadastrado com sucesso!");
    }

    public void RemoverVeiculo()
    {
        Console.Write("Digite a placa: ");
        string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (!veiculos.Contains(placa))
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }

        Console.Write("Digite a quantidade de horas: ");

        if (!int.TryParse(Console.ReadLine(), out int horas) || horas < 0)
        {
            Console.WriteLine("Quantidade de horas inválida.");
            return;
        }

        decimal total = precoInicial + precoPorHora * horas;

        veiculos.Remove(placa);

        Console.WriteLine($"Veículo {placa} removido.");
        Console.WriteLine($"Valor a pagar: R$ {total:F2}");
    }

    public void ListarVeiculos()
    {
        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo estacionado.");
            return;
        }

        Console.WriteLine("Veículos estacionados:");

        foreach (string placa in veiculos)
        {
            Console.WriteLine(placa);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Sistema de Estacionamento");

        Console.Write("Informe o preço inicial: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal inicial) || inicial < 0)
            return;

        Console.Write("Informe o preço por hora: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal hora) || hora < 0)
            return;

        Estacionamento estacionamento = new(inicial, hora);

        bool executar = true;

        while (executar)
        {
            Console.WriteLine("\n===== ESTACIONAMENTO =====");
            Console.WriteLine("1 - Cadastrar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Encerrar");
            Console.Write("Escolha uma opção: ");

            switch (Console.ReadLine())
            {
                case "1":
                    estacionamento.AdicionarVeiculo();
                    break;

                case "2":
                    estacionamento.RemoverVeiculo();
                    break;

                case "3":
                    estacionamento.ListarVeiculos();
                    break;

                case "4":
                    executar = false;
                    Console.WriteLine("Sistema encerrado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }
}
