using System;

    class Program24
{
    static void Main()
    {
        int numero, numMaior = 0, numMenor = 0;
        double altura, maiorAltura = 0, menorAltura = double.MaxValue;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Digite o número do aluno: ");
            numero = int.Parse(Console.ReadLine());

            Console.Write("Digite a altura do aluno (em metros): ");
            altura = double.Parse(Console.ReadLine());

            if (altura > maiorAltura)
            {
                maiorAltura = altura;
                numMaior = numero;
            }

            if (altura < menorAltura)
            {
                menorAltura = altura;
                numMenor = numero;
            }
        }

        Console.WriteLine("\nAluno mais alto:");
        Console.WriteLine("Número: " + numMaior);
        Console.WriteLine("Altura: " + maiorAltura + " m");

        Console.WriteLine("\nAluno mais baixo:");
        Console.WriteLine("Número: " + numMenor);
        Console.WriteLine("Altura: " + menorAltura + " m");
    }
}