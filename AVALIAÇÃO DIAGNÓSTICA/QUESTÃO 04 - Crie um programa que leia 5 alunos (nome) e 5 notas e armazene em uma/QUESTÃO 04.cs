using System;

class Program
{
    static void Main(string[] args)
    {
        string[,] alunos = new string[5, 2]; // Matriz para armazenar nome e nota
        int contador = 0;
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar média das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    if (contador < 5)
                    {
                        Console.Write("Digite o nome do aluno: ");
                        alunos[contador, 0] = Console.ReadLine();
                        Console.Write("Digite a nota do aluno: ");
                        alunos[contador, 1] = Console.ReadLine();
                        contador++;
                    }
                    else
                    {
                        Console.WriteLine("Limite de alunos atingido.");
                    }
                    break;

                case 2:
                    Console.WriteLine("Alunos cadastrados:");
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine($"Nome: {alunos[i, 0]}, Nota: {alunos[i, 1]}");
                    }
                    break;

                case 3:
                    double soma = 0;
                    for (int i = 0; i < contador; i++)
                    {
                        soma += double.Parse(alunos[i, 1]);
                    }
                    double media = soma / contador;
                    Console.WriteLine($"A média das notas é: {media}");
                    break;

                case 4:
                    continuar = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}