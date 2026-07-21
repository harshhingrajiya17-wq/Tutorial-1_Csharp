using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical20
    {
        static void Main(string[] args)
        {
            int num = 1;
            int rows = 4;
            for (int i = 1; i <= rows; i++)
            {
                for (int j = i; j < rows; j++)
                    Console.Write(" ");
                for (int k = 1; k <= i; k++)
                {
                    Console.Write(num + " ");
                    num++;
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }

    }
}
