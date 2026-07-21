using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical14
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Number: ");
            string num = Console.ReadLine();
            foreach (char ch in num)
            {
                switch (ch)
                {
                    case '0': Console.Write("Zero "); break;
                    case '1': Console.Write("One "); break;
                    case '2': Console.Write("Two "); break;
                    case '3': Console.Write("Three "); break;
                    case '4': Console.Write("Four "); break;
                    case '5': Console.Write("Five "); break;
                    case '6': Console.Write("Six "); break;
                    case '7': Console.Write("Seven "); break;
                    case '8': Console.Write("Eight "); break;
                    case '9': Console.Write("Nine "); break;
                }

            }
        }
