namespace Aula15;

public class Program
{
    public static void Main()
    {
        //Coleções (listas)
        List<int> numberList = new List<int>() { 1, 2, 3, 4, 5 };
        //numberList = [1, 2, 3, 4, 5];
        
        foreach (int number in numberList) // para cada elemento da coleção (lista) faça algo
        {
            //faça algo
            Console.WriteLine(number);
        }
    }
}