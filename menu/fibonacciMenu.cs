using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursividade.menu
{
    internal class fibonacciMenu
    {
        public void MenuFibonacci() 
        { 
            Console.Write("| Enter the position in the Fibonacci sequence: ");
            int position = int.Parse(Console.ReadLine());

            long result = CalcularFibonacci(position);

            Console.Write($"| The Fibonacci number at position {position} is : {result}");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

        public long CalcularFibonacci(int n)
        {
            if (n <= 0) return 0;
            if (n == 1) return 1;
            return CalcularFibonacci(n - 1) + CalcularFibonacci(n - 2);
        }   

    }
}
