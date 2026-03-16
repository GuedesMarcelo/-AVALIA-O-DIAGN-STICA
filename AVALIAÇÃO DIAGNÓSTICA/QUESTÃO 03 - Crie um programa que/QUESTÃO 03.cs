using System;

class Program
{
    static void Main()
    {
        int[] numeros = new int[10];
        int maiorNumero = int.MinValue;

        Console.WriteLine("Digite 10 números:");

        for (int i = 0; i < 10; i++)
        {
            numeros[i] = Convert.ToInt32(Console.ReadLine());
            if (numeros[i] > maiorNumero)
            {
                maiorNumero = numeros[i];
            }
        }

        Console.WriteLine("O maior número digitado é: " + maiorNumero);
    }
}