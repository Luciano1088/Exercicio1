using System;

namespace Exercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, soma;

            Console.WriteLine("Digite o primeiro número inteiro");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número inteiro");
            n2 = int.Parse(Console.ReadLine());
            soma = n1 + n2;
            Console.WriteLine("A soma dos dois números é " + soma);
        }
    }
}