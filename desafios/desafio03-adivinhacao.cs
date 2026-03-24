using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int numeroSecreto = random.Next(1, 21);
        int tentativa = 0;

        Console.WriteLine("Adivinhe o número entre 1 e 20!");

        while (tentativa != numeroSecreto)
        {
            Console.Write("Digite sua tentativa: ");
            tentativa = int.Parse(Console.ReadLine());

            if (tentativa > numeroSecreto)
                Console.WriteLine("Muito alto!");
            else if (tentativa < numeroSecreto)
                Console.WriteLine("Muito baixo!");
        }

        Console.WriteLine("Parabéns! Você acertou!");
    }
}