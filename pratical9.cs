using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical9
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            string result = "";
            foreach (char ch in name)
            {
                if (Char.IsUpper(ch))
                    result += Char.ToLower(ch);
                else if (Char.IsLower(ch))
                    result += Char.ToUpper(ch);
                else
                    result += ch;
            }
            Console.WriteLine("Toggle Case: " + result);
            Console.ReadKey();
        }

    }
}
