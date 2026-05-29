namespace Aula08
{

    public class Program()
    {
    
        public static void Main()
        {
            Console.WriteLine("--Operadores Relacionais--");
            Console.WriteLine("Digite o primeiro numero (x).");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo numero (y).");
            int y = Convert.ToInt32(Console.ReadLine());

            string result;


            //Operador de Igualdade (==)
            if (x == y)
            {
                result = "Os numeros são iguais.";
            }
            else
            {
                result = "Os numeros são diferentes.";
            }
            
            Console.WriteLine("\nIgualdade: " + result);

            //Operador de Desigualdade (!=)
            if (x != y)
            {
                result = "Os numeros são diferentes.";
            }
            else
            {
                result = "Os numeros são iguais.";
            }
            Console.WriteLine("\nDesigualdade: " + result);

            //Operador de Maior que (>)
            if (x > y)
            {
                result = "O numero " + x + " é maior que " + y;
            }
            else
            {
                result = "O numero " + x + " não é maior que " + y;
            }
            Console.WriteLine("\nMaior que: > " + result);

            //Operador de Menor que (<)
            if (x < y)
            {
                result = "O numero " + x + " é menor que " + y;
            }
            else
            {
                result = "O numero " + x + " não é menor que " + y;
            }
            Console.WriteLine("\nMenor que: < " + result);

            //Operador de Maior ou Igual que (>=)
            if (x >= y)
            {
                result = "O numero " + x + " é maior ou igual que " + y;
            }
            else
            {
                result = "O numero " + x + " não é maior ou igual que " + y;
            }
            Console.WriteLine("\nMaior ou Igual que: >= " + result);

            //Operador de Menor ou Igual que (<=)
            if (x <= y) 
            {
                result = "O numero " + x + " é menor ou igual que " + y;
            }
            else
            {
                result = "O numero " + x + " não é menor ou igual que " + y;
            }
            Console.WriteLine("\nMenor ou Igual que: <= " + result);

        }
    }
}