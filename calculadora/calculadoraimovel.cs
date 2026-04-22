using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Calculadora de imóvel");

        Console.Write("Digite a área do imóvel: ");
        double area = double.Parse(Console.ReadLine());

        Console.Write("Digite o valor do metro quadrado: ");
        double metroQuadrado = double.Parse(Console.ReadLine());

        Console.Write("Qual o tipo do imóvel? (Casa, Kitnet, Apartamento): ");
        string imovelTipo = Console.ReadLine().ToLower();

        Console.Write("Quantos quartos tem? ");
        int qtdQuartos = int.Parse(Console.ReadLine());

        double valorTotal = area * metroQuadrado;

        if (imovelTipo == "apartamento")
        {
            Console.Write("Qual o andar? ");
            int andar = int.Parse(Console.ReadLine());

            valorTotal *= 1.10;
            valorTotal *= (1 + andar * 0.01);
        }
        else if (imovelTipo == "casa")
        {
            valorTotal *= 1.05;
        }
        else if (imovelTipo == "kitnet")
        {
            valorTotal *= 1.02;
        }

        if (qtdQuartos < 4)
        {
            valorTotal *= 1.05;
        }
        else
        {
            valorTotal *= 1.10;
        }

        double aluguel = valorTotal * 0.01;

        Console.WriteLine("Valor total do imóvel: R$ " + valorTotal);
        Console.WriteLine("Valor do aluguel: R$ " + aluguel);
    }
}