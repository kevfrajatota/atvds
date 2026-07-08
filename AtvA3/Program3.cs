using System;

class Program3
{
    static void Main()
    {
        int[,] matriz = new int[4, 5];
        Dictionary<int, int> ocorrencias = new Dictionary<int, int>();

        
        Console.WriteLine("Digite os elementos da matriz:");

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write($"M[{i},{j}] = ");
                matriz[i, j] = int.Parse(Console.ReadLine());

                
                if (ocorrencias.ContainsKey(matriz[i, j]))
                {
                    ocorrencias[matriz[i, j]]++;
                }
                else
                {
                    ocorrencias[matriz[i, j]] = 1;
                }
            }
        }

        
        Console.WriteLine("\nOcorrências de cada elemento:");

        foreach (var item in ocorrencias)
        {
            Console.WriteLine($"Número {item.Key}: {item.Value} ocorrência(s)");
        }
    }
}