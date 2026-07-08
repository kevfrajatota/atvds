using System;

class Program
{
    static void Main()
    {
        int[,] M = new int[10, 20];
        long produto = 1;
        bool encontrou = false;

    
        Console.WriteLine("Digite os elementos da matriz 10x20:");

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 20; j++)
            {
                Console.Write($"M[{i},{j}] = ");
                M[i, j] = int.Parse(Console.ReadLine());
            }
        }

        
        Console.WriteLine("\nMaior elemento de cada linha:");

        for (int i = 0; i < 10; i++)
        {
            int maior = M[i, 0];

            for (int j = 1; j < 20; j++)
            {
                if (M[i, j] > maior)
                {
                    maior = M[i, j];
                }
            }

            Console.WriteLine($"Linha {i}: {maior}");
        }

        
        Console.WriteLine("\nMédia dos elementos de cada coluna:");

        for (int j = 0; j < 20; j++)
        {
            int soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += M[i, j];
            }

            double media = (double)soma / 10;
            Console.WriteLine($"Coluna {j}: {media:F2}");
        }

        
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 20; j++)
            {
                if (M[i, j] != 0)
                {
                    produto *= M[i, j];
                }
            }
        }

        Console.WriteLine($"\nProduto dos elementos diferentes de zero: {produto}");

        
        Console.Write("\nDigite um valor para procurar na matriz: ");
        int valor = int.Parse(Console.ReadLine());

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 20; j++)
            {
                if (M[i, j] == valor)
                {
                    Console.WriteLine($"Valor encontrado na posição: Linha {i}, Coluna {j}");
                    encontrou = true;
                }
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Valor não encontrado na matriz.");
        }
    }
}