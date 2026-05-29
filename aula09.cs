using System;

namespace Aula09
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("--Operadores Logicos--");

            bool isLogged = true;
            bool hasAdminAcces = false;

            Console.WriteLine("\nInformações do usuário:");
            Console.WriteLine("Usuário logado: " + isLogged);
            Console.WriteLine("Usuário tem acesso de administrador: " + hasAdminAcces);


            Console.WriteLine("\nPermissões:");

            //Operador lógico OR (||) ou
            if (isLogged || hasAdminAcces)
            {
                Console.WriteLine("\nAcesso concedido. Bem-vindo, usuário!");
            }
            else
            {
                Console.WriteLine("\nAcesso negado. Por favor, faça login ou obtenha acesso de administrador.");
            }

            //Operador lógico AND (&&) e
            if (isLogged && hasAdminAcces)
            {
                Console.WriteLine("\nAcesso concedido. Bem-vindo, Administrador!");
            }
            else
            {
                Console.WriteLine("\nAcesso ao painel de administração negado.");
            }

            //Operador lógico NOT (!) negação
            if (!isLogged)
            {
                Console.WriteLine("\nUsuário não está logado. Por favor, faça login."); 
            }
            else
            {
                Console.WriteLine("\nUsuário está logado.");
            }

        }
    }



}
