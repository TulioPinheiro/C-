namespace Aula11;

public class program
{
    public static void Main()
    {
        //int number = 1; boolean varContinue = true;


        //switch (number) (boolValeu)
        //{
        //    case 1: case : true:
        //        Console.WriteLine("O número é 1"); (o valor e True)
        //        break;
            
        //    case 2: case : false:
        //        Console.WriteLine("O número é 2");  ( o valor e False)
        //        break;


            
        Console.WriteLine("Dia da semana ");
        Console.Write("Digite um número de 1 a 7: ");
        int dayOfWeek = Convert.ToInt32(Console.ReadLine());

        switch (dayOfWeek)
        {
            case 1:
                Console.WriteLine("O dia da semana é : Domingo");
                break;
            case 2:
                Console.WriteLine("O dia da semana é : Segunda feira");
                break;
            case 3:
                Console.WriteLine("O dia da semana é : Terça feira");
                break;
            case 4:
                Console.WriteLine("O dia da semana é : Quarta feira");
                break;
            case 5:
                Console.WriteLine("O dia da semana é : Quinta feira");
                break;
            case 6:
                Console.WriteLine("O dia da semana é : Sexta feira");
                break;
            case 7:
                Console.WriteLine("O dia da semana é : Sabado");
                break;

            default:
                Console.WriteLine("Número inválido. Digite um número de 1 a 7.");
                break;
        
        }

    }
}    

