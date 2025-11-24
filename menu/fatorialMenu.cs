using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursividade.menu
{
    internal class fatorialMenu
    {
        public void MenuFatorial()
        {
            Console.Write("Enter the number: ");
            int number = int.Parse(Console.ReadLine()); 

            long result = CalcularFatorial(number);

            Console.Write($"\n\t| {number}! is equal to : {result}.\n");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

        public long CalcularFatorial(int n)
        {
            if (n <= 1) return 1;
            return n * CalcularFatorial(n - 1);
        }
    }
}
