namespace Aula07;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("--Operadores de Atribuição--");

        //Inicializar a variável
        int x = 10;
        Console.WriteLine("Valor Inicial da variavel é " + x);

        //Operador de atribuição simples (=)
        x= 20;
        Console.WriteLine("\nAtribuição Simples: (=)");
        Console.WriteLine("Valor da x " + x);

        //Atribuição Composta (incremento) (++)
        x ++; //Equivalente a x = x + 1

        Console.WriteLine("\nAtribuição Composta (incremento): (++)");
        Console.WriteLine("Novo Valor da x : " + x);

        //Atribuição Composta (+=)
        x += 10; //Equivalente  x = x + 10
        Console.WriteLine("\nAtribuição Composta (+=):");
        Console.WriteLine("Novo Valor da x : " + x);

        //Atribuição Composta (-=)
        x -= 10; //Equivalente  x = x - 10
        Console.WriteLine("\nAtribuição Composta (-=):");
        Console.WriteLine("Novo Valor da x : " + x);

        //Atribuição Composta (*=)
        x *= 10; //Equivalente  x = x * 10
        Console.WriteLine("\nAtribuição Composta (*=):");
        Console.WriteLine("Novo Valor da x : " + x);

        //Atribuição Composta (/=)
        x /= 10; //Equivalente a x = x / 10
        Console.WriteLine("\nAtribuição Composta (/=):");
        Console.WriteLine("Novo Valor da x : " + x);
    }
}