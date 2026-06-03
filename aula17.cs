namespace aula17;

public class Program
{
    public static void Main()
    {
        string separator = "-----------------------------";
        //1.Declaração com inicialização de valores
        List<string>fruits = new List<string>()
        {
            "Manga",
            "Banana",
            "Maçã",
            "Laranja"
        };

        //2. Acessar os valores da coleção
        Console.WriteLine(fruits[0]); // Acessa o primeiro elemento da coleção (Manga)

        Console.WriteLine(separator);
        foreach (string fruit in fruits) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }

        //3.Adicionar elementos a coleção
        fruits.Add("Abacaxi"); // Adiciona "Abacaxi" ao final
        fruits.Add("Uva"); // Adiciona "Uva" ao final
        Console.WriteLine(separator);
        Console.WriteLine("Frutas disponíveis após adição:");
        foreach (string fruit in fruits) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }

        //4. Remover elementos da coleção
        fruits.Remove("Banana"); // Remove "Banana" da coleção
        Console.WriteLine(separator);
        Console.WriteLine("Frutas disponíveis após remoção:");
        foreach (string fruit in fruits) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }

        //5. Contagem de elementos
        Console.WriteLine(separator);
        Console.WriteLine($"Número total de frutas: {fruits.Count}"); // Imprime o número total de frutas na coleção

        //6. Modificar elementos da coleção
        fruits[1] = "Pera"; // Modifica o segundo elemento da coleção para "Pera"
        Console.WriteLine(separator);
        Console.WriteLine("Frutas disponíveis após modificação:");
        foreach (string fruit in fruits) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }

        //7. Limpar a lista
        fruits.Clear(); // Remove todos os elementos da coleção
        Console.WriteLine(separator);
        Console.WriteLine("Frutas disponíveis após limpar a lista:");
        foreach (string fruit in fruits) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(fruit); // Imprime o nome da fruta
        }
        Console.WriteLine(separator);

        //8; Declarar sem inicializar
        List<int> numbers = new List<int>(); // Declaração de uma lista de inteiros sem inicialização de valores
        numbers.Add(10); // Adiciona o número 10 à lista
        numbers.Add(20); // Adiciona o número 20 à lista
        numbers.Add(30); // Adiciona o número 30 à lista
        
        foreach (int number in numbers) // para cada elemento da coleção faça algo
        {
            Console.WriteLine(number); // Imprime o número
        }
    }
}