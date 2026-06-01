namespace Aula12;

public class program
{
    public static void Main()
    {
        //ex1
        //int i = 0;

        //while (i <= 5)
        //{
        //    Console.WriteLine("Loop Infinito");
        //    i++;
        //}
        double budget = 100;

        while (budget > 0)
        {
            Console.WriteLine(budget);
            //Realizando alguma operação
            budget -- ;
        }
        Console.WriteLine("Ateção, seu orçamento acabou");
    }
}