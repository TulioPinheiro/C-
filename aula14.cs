using System.Runtime.CompilerServices;

namespace Aula14;

public class program
{
    public static void Main()
    {
        /*
        for (condição 1; condição 2; condição 3)
        {
            // Code que será executado
        }
            Condição 1 é executada (uma vez ) antes da execução do bloco de codigo

            Condição 2 define a condição para executar  o bloco de código.

            Condição 3 é executado (toda vezes ) após o bloco de código ter sido executado.
        */
        // exemplo 1
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(i);
        }

        // exemplo 2
        Console.WriteLine("== Tabela de Multiplicação ==");

        for (int i = 1; i <=10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{i * j,6}");
            }
            Console.WriteLine();
        }
    }
}