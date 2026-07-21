using System;
using System.Collections.Generic;
using System.Text;

namespace tutorial1
{
    internal class pratical15
    {
        static void Main(string[] args)
        {
            int num, temp, rem, sum = 0;
            Console.Write("Enter Number: ");
            num = Convert.ToInt32(Console.ReadLine());

            temp = num;
            while (temp > 0)
            {
                rem = temp % 10;
                sum += rem * rem * rem;
                temp = temp / 10;
            }
            if (sum == num)
                Console.WriteLine("Armstrong Number");
            else
                Console.WriteLine("Not Armstrong Number");
            Console.ReadKey();
        }

    }
}
