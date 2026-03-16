using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o número inicial: ");
        int numeroInicial = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o número final: ");
        int numeroFinal = Convert.ToInt32(Console.ReadLine());

        if (numeroInicial < numeroFinal)
        {
            for (int i = numeroInicial; i <= numeroFinal; i++)
            {
                Console.WriteLine(i);
            }
        }
        else
        {
            Console.WriteLine("O número inicial deve ser menor que o número final.");
        }
    }
}