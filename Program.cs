using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[6];

        Console.WriteLine("----Entrando com 6 números inteiros----");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"Digite o {i + 1}º numero: ");
            numbers[i] = int.Parse(Console.ReadLine());
        }

        bool crescente = true;
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < numbers[i - 1])
            {
                crescente = false;
                break;
            }
        }
        if (crescente)
        {
            Console.WriteLine("Os números estão em ordem crescente.");
        }
        else
        {
            Console.WriteLine("Os números não estão em ordem crescente.");
        }
    }
}