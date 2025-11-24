using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursividade.menu
{
    internal class sumMenu
    {
        public void MenuSum()
        {
            Console.Write("| Enter the number to sum up to: ");
            int number = int.Parse(Console.ReadLine());

            long result = CalcularSoma(number);
            Console.Write($"| The sum of numbers from 1 to {number} is : {result}");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

        int CalcularSoma(int n)
        {
            return n == 0 ? 0 : (n == 1 ? 1 : n + CalcularSoma(n - 1));
        }
    }
}
