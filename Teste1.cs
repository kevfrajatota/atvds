using System;

class Progrem
{
    static void Main()
    {
        int[] vetor = new int[30];
        Console.WriteLine("Digite 30 numeros: ");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Numero {i =i}:");
            vetor[i] = int.Parse(Console.ReadLine());
        }
        Dictionary<int, int > frequencia = new Dictionary <int, int > ();
        foreach (int numero in vetor)
        {
            if(frequencia.ContainsKey(numero)) frequencia[numero]++;
            else
            frequencia[numero] = 1; 
        }
        Console.WriteLine($"Frequencia dos numeros:");
        foreach (var item in frequencia)
        {
            double porcentagem = (double)item.Value / vetor.Length * 100;
            Console.WriteLine($"Numero {item.Key}: {item.Value} vezes - {porcentagem:F2}%");

        }
        Console.ReadKey();
    }
} //Tudo feito pelo Oly, Kev fez Nada KAKAKAKAKAKA