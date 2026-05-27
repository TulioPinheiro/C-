
namespace Aula04;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("-----Login-----");
        
        //Solicitar o nome do Usuário    
        Console.WriteLine("Digite seu nome.");
        string nome = Console.ReadLine();

        //Solicitar a idade do usuário
        Console.WriteLine("Digite sua idade.");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("---- Processando seu login ---");
        Console.WriteLine("Nome do usuário é " + nome);
        Console.WriteLine("Idade do usuário é " + age);
    }
}