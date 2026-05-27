namespace Aula05
{
    public class Program
    {
        public static void Main ()
        {
            Console.WriteLine("-----Calculadora Bem Simples-----");

            Console.WriteLine("Digite o primeiro número.");
            int number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o segundo número.");
            int number2 = Convert.ToInt32(Console.ReadLine());

            int sum = number + number2;
            int sub = number2 - number;
            int mult = number * number2;
            int div = number2 / number;
            int mod = number2 % number;

            Console.WriteLine("O valor da soma é " + sum);
            Console.WriteLine("O valor da subtração é " + sub);
            Console.WriteLine("O valor da multiplicação é " + mult);
            Console.WriteLine("O valor da divisão é " + div);
            Console.WriteLine("O valor do resto da divisão é " + mod);
        }
    }
}