using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical10
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Mobile Number: ");
            string mobile = Console.ReadLine();
            string result = mobile.Substring(0, 5) + "XXXXX";

            Console.WriteLine("Output: " + result);
            Console.ReadKey();
        }

    }
}
