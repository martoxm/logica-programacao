using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 5, 12, 3, 20, 7, 9 };

        int maior = numeros[0];
        int menor = numeros[0];

        foreach (int n in numeros)
        {
            if (n > maior) maior = n;
            if (n < menor) menor = n;
        }

        Console.WriteLine($"Maior número: {maior}");
        Console.WriteLine($"Menor número: {menor}");
    }
}