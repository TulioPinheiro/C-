namespace Aula10;

public class Program
{
    public static void Main()
    {
        bool varContinue = true;

        while (varContinue)
        {
            Console.WriteLine("----- Calculadora Simples -----");

            // Primeiro número
            Console.Write("Digite o primeiro número: ");
            double number = Convert.ToDouble(Console.ReadLine());

            // Segundo número
            Console.Write("Digite o segundo número: ");
            double number2 = Convert.ToDouble(Console.ReadLine());

            // Menu
            Console.WriteLine("\nEscolha a operação:");
            Console.WriteLine("1 - Soma (+)");
            Console.WriteLine("2 - Subtração (-)");
            Console.WriteLine("3 - Multiplicação (*)");
            Console.WriteLine("4 - Divisão (/)");

            Console.Write("Opção: ");
            int operation = Convert.ToInt32(Console.ReadLine());


            double result = 0;
            
            //Condições
            if (operation == 1)
            {
                result = number + number2;
            }
            else if (operation == 2)
            {
                result = number - number2;
            }
            else if (operation == 3)
            {
                result = number * number2;
            }
            else if (operation == 4)
            {
                if (number2 != 0)
                {
                    result = number / number2;
                }
                else
                {
                    Console.WriteLine("Erro: Divisão por zero não é permitida.");
                }
            }   
            else ;
            {
                Console.WriteLine("Opção inválida.");
            }
            Console.WriteLine($"Resultado: {result}");

            // Continuar ou não
            Console.Write("\nDeseja realizar outra operação? (s/n): ");
            string response = Console.ReadLine().ToUpper().Split()[0];

            if (response != "S")
            {
                varContinue = false;
                
            }
        }
        Console.WriteLine("Obrigado por usar a calculadora!");
    }        
}