using System;

class Program
{
    static void Main()
    {
        Console.Write("Quantos termos da sequência Fibonacci deseja ver? ");
        int termos = int.Parse(Console.ReadLine());

        int a = 0, b = 1, c;

        Console.Write($"{a} {b} ");

        for (int i = 2; i < termos; i++)
        {
            c = a + b;
            Console.Write($"{c} ");
            a = b;
            b = c;
        }
    }
}