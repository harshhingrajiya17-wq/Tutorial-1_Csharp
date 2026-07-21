using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical5
    {
        static void Main(string[] args)
        {
            int n, fact = 1;      // Declare variables

            Console.WriteLine("Enter Number : "); // Ask user 
            string str = Console.ReadLine();      // Read input
            n = Convert.ToInt32(str);             // Convert to integer
            for (int i = 1; i <= n; i++)      // Loop from 1 to n
            {
                fact = fact * i; // Calculate factorial
            }
            Console.WriteLine("Factorial : {0}", fact); // Display result
            Console.Read();
        }

    }
}
