using System;

class Program1
{
    static void Main()
    {
        int[,] M = new int[15, 15];
        Random random = new Random();

        
        Console.WriteLine("Matriz:\n");

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                M[i, j] = random.Next(0, 100);
                Console.Write(M[i, j].ToString().PadLeft(4));
            }
            Console.WriteLine();
        }

        
        int maior = M[0, 0];
        int linhaMaior = 0;

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (M[i, j] > maior)
                {
                    maior = M[i, j];
                    linhaMaior = i;
                }
            }
        }

        
        int minimax = M[linhaMaior, 0];

        for (int j = 1; j < 15; j++)
        {
            if (M[linhaMaior, j] < minimax)
            {
                minimax = M[linhaMaior, j];
            }
        }

        Console.WriteLine($"\nMaior elemento da matriz: {maior}");
        Console.WriteLine($"Linha do maior elemento: {linhaMaior}");
        Console.WriteLine($"Elemento minimax: {minimax}");
    }
}