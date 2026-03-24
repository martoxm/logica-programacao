using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o primeiro número: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Escolha a operação (+, -, *, /): ");
        char op = char.Parse(Console.ReadLine());

        double resultado = 0;

        switch (op)
        {
            case '+': resultado = n1 + n2; break;
            case '-': resultado = n1 - n2; break;
            case '*': resultado = n1 * n2; break;
            case '/': resultado = n1 / n2; break;
            default:
                Console.WriteLine("Operação inválida.");
                return;
        }

        Console.WriteLine($"Resultado: {resultado}");
    }
}