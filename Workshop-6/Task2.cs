using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class Calculator
    {
        // Create the delegate
        public delegate int Calculate(int x, int y);

        public static int Add(int x, int y)
        {
            Console.WriteLine($"Adding {x} + {y}");
            return x + y;
        }

        public static int Subtract(int x, int y)
        {
            Console.WriteLine($"Subtracting {x} - {y}");
            return x - y;
        }
    }
}
