using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a primeira nota: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Digite a segunda nota: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Digite a terceira nota: ");
        double n3 = double.Parse(Console.ReadLine());

        double media = (n1 + n2 + n3) / 3;

        Console.WriteLine($"Média final: {media:F2}");

        if (media >= 7)
            Console.WriteLine("Aprovado!");
        else if (media >= 5)
            Console.WriteLine("Recuperação.");
        else
            Console.WriteLine("Reprovado.");
    }
}