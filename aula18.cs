namespace Aula18;
using System.IO;

public class Program
{
    public static void Main()
    {
        //1. Criar um arquivo 

        File.WriteAllText("exemplo.txt", "Olá, este é um exemplo de arquivo criado em C#!"); // Cria um arquivo chamado "exemplo.txt" com o conteúdo especificado

        Console.WriteLine("Arquivo 'exemplo.txt' criado com sucesso!");// Imprime uma mensagem de sucesso no console

        //2. Criar arquivo em um local específico
        string caminho = @"C:\Users\Tulio\Desktop\C#exemplo2.txt";

        string content = "Este arquivo foi criado em um local específico!";

        File.WriteAllText(caminho, content);

        Console.WriteLine($"Arquivo 'exemplo2.txt' criado com sucesso em {caminho}!");

        //3. Criar um arquivo Word
        string path = @"C:\Users\Tulio\Desktop\"; // Define o caminho onde o arquivo será criado
        string fileName = "exemplo3.Doc"; // Define o nome do arquivo a ser criado
        string filePath = path + fileName;  // Combina o caminho e o nome do arquivo para obter o caminho completo
        string content = "Este arquivo foi criado em um local específico!"; // Define o conteúdo que será escrito no arquivo

        File.WriteAllText(filePath, content); // Cria um arquivo com o caminho completo e escreve o conteúdo especificado nele

        Console.WriteLine($"Arquivo Word criado com sucesso em {filePath}!");

        //4. Inserir um parágrafo em um arquivo 
        string path = @"C:\Users\Tulio\Desktop\"; // Define o caminho onde o arquivo será criado
        string fileName = "exemplo3.Doc"; // Define o nome do arquivo a ser criado
        string filePath = path + fileName;  // Combina o caminho e o nome do arquivo para obter o caminho completo
      
        string additionalContent = "|  Este é um parágrafo adicional que será adicionado ao arquivo!"; // Define o conteúdo adicional que será adicionado ao arquivo

        File.AppendAllText(filePath, additionalContent);
        Console.WriteLine($"Arquivo Word criado com sucesso em {filePath}!");

        //5. Ler o arquivo
        string path = @"C:\Users\Tulio\Desktop\"; // Define o caminho onde o arquivo será criado
        string fileName = "exemplo3.Doc"; // Define o nome do arquivo a ser criado
        string filePath = path + fileName;  // Combina o caminho e o nome do arquivo para obter o caminho completo

        string fileContent = File.ReadAllText(filePath); // Lê o conteúdo do arquivo especificado e armazena em uma variável
        Console.WriteLine(fileContent); // Imprime o conteúdo do arquivo no console
        

    }
}