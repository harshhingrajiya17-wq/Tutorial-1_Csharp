using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical3
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write("Enter Number: ");
            num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
                Console.WriteLine("Number is Even");
            else
                Console.WriteLine("Number is Odd");

            Console.ReadKey();
        }

    }
}
