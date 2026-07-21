using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical21
    {
        static void Main(string[] args)
        {
            int n, digit;
            int term = 0, sum = 0;
            Console.Write("Enter number of terms: ");
            n = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter digit: ");
            digit = Convert.ToInt32(Console.ReadLine());
            Console.Write("Series: ");
            for (int i = 1; i <= n; i++)
            {
                term = term * 10 + digit;
                sum += term;
                Console.Write(term);
                if (i < n)
                    Console.Write(" + ");
            }

            Console.WriteLine("\nSum = " + sum);
            Console.ReadKey();
        }

    }
}
