namespace Aula11;

public class program
{
    public static void Main()
    {  
        Console.WriteLine(" Desempenho escolar ");
        Console.WriteLine("Digite sua nota ");
        int score = Convert.ToInt32(Console.ReadLine());

        switch (score)
        {
            case 10:
                Console.WriteLine("Excelente");
                break;
            case 9:
                Console.WriteLine("Muito bom");
                break;
            case 8:
                Console.WriteLine("Bom");
                break;
            case 7:
                Console.WriteLine("Regular");
                break;
            case 6:
                Console.WriteLine("Insuficiente");
                break;
            default:
                Console.WriteLine("Nota inválida. Digite uma nota entre 0 e 10.");
                break;
        
        }
    }   
}    