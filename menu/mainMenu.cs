using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursividade.menu
{
    internal class mainMenu
    {
        public void Menu()
        {
            bool continueLoop = true;   
            do
            {
                Console.Clear();
                Console.WriteLine("| ------        Recursion Menu");
                Console.WriteLine("| 1 - Factorial");
                Console.WriteLine("| 2 - Fibonacci");
                Console.WriteLine("| 3 - Sum");
                Console.WriteLine("|  - ");
                Console.WriteLine("| 0 - Sair");
                Console.Write("Escolha uma opção: ");
                string choice = Console.ReadLine();
                Console.Clear();
                switch (choice)
                {
                    case "1":
                        fatorialMenu fatorial = new fatorialMenu();
                        fatorial.MenuFatorial();
                        break;
                    case "2":
                        fibonacciMenu fibonacci = new fibonacciMenu();
                        fibonacci.MenuFibonacci();
                        break;
                    case "3":
                        sumMenu sum = new sumMenu();
                        sum.MenuSum();
                        break;
                    case "0":
                        continueLoop = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
                if (!continueLoop)
                    break;
            } while (true);
        }
    }
}
