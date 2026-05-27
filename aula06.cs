namespace Aula06
{
    public class Program  
    {
        public static void Main()
        {
            Console.WriteLine("=== Verificador de numeros Pares e Impares ===");
            Console.WriteLine("Digite um numero inteiro.");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine("O numero " + number + " é par.");
            }
            else
            {
                Console.WriteLine("O numero " + number + " é impar.");
            }
        }
    }
}


// int result = number % 2;
// if (result == 0)
// {
//     Console.WriteLine("O numero " + number + " é par.");
// }
// else
// {
//     Console.WriteLine("O numero " + number + " é impar.");
// }