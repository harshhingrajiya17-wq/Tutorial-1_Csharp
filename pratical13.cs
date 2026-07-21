using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical13
    {
        static void Main(string[] args)
        {
            int a = 0, b = 1, c;
            Console.Write(a + " " + b + " ");
            for (int i = 1; i <= 9; i++)
            {
                c = a + b;
                Console.Write(c + " ");
                a = b;
                b = c;
            }
            Console.ReadKey();
        }

    }
}
