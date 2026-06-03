namespace Aula16;

public class Program
{
    public static void Main()
    {
        string separator = "--------------------------------";

        //1. Declaração de Array "dicionario" incializando os valores
        string[] fruits = {"Manga", "Banana", "Maçã", "Laranja"};

        Console.WriteLine("Frutas disponíveis:");
      

        //2. Acessar os valores do Array
        Console.WriteLine(fruits[0]); // Acessa o primeiro elemento do array (Manga)

        Console.WriteLine(separator);

        foreach (string fruit in fruits) // para cada elemento do array faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }

        //3. Contagem de Indices
        Console.WriteLine("Quantidade de Indices ;" + fruits.Length); // Imprime a quantidade de elementos no array 

        Console.WriteLine(separator);

        //4. Alterar os valores 
        Console.WriteLine("O Valor antes da alteração: " + fruits[1]); // Imprime o valor do segundo elemento do array (Banana)
        
        fruits[1] = "Abacaxi"; // Altera o segundo elemento do array para "Abacaxi"

        Console.WriteLine("O Valor depois da alteração: " + fruits[1]); // Imprime o valor do segundo elemento do array (Abacaxi)

        Console.WriteLine(separator);

        //5. Declaração sem inicializar
        int[] numbers = new int[5]; // Declara um array de inteiros com 5 elementos (inicializados com 0)
        numbers[0] = 10; // Atribui o valor 10 ao primeiro elemento do array
        numbers[1] = 20; // Atribui o valor 20 ao segundo
        numbers[2] = 30; // Atribui o valor 30 ao terceiro
        numbers[3] = 40; // Atribui o valor 40 ao quarto
        numbers[4] = 50; // Atribui o valor 50 ao quinto
        numbers[5] = 60; // Tenta atribuir o valor 60 ao sexto elemento do array (isso causará um erro de índice fora do intervalo)
        // Imprime os valores do array usando um loop foreach
        // não é possível acessar o índice 5, pois o array foi declarado com 5 elementos (índices de 0 a 4)
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}