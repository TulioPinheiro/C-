
namespace Aula03;

public class Program
{
    public static void Main()
    {
        int number = 33;

        number = 20;

        number = 10;
        
        Console.WriteLine("O valor da variavel é " + number);

        number = 10;

        Console.WriteLine($"O valor novo da variavel é " + number);

        var variavel = "Teste";

        Console.WriteLine("O valor da variavel é " + variavel);

        dynamic variable = 20;

        variable = "Agora sou uma string";

        Console.WriteLine("O valor da variavel é " + variable);

    }
}