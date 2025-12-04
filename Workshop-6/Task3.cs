using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class ProcessData
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            Console.Write("Matches: ");
            foreach (int num in numbers)
            {
                // Checking for the conditions. 
                if (condition(num) == true)
                {
                    Console.Write(num + " ");
                }
            }
            Console.WriteLine(); 
        }
    }
}
