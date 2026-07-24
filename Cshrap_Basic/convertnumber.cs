using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class convertnumber
    {
        public static void converttox()
        {
            Console.WriteLine("Enter your Mobile number :");
            string num = Console.ReadLine();

            int n = num.Length;
            if (n > 10)
            {
                Console.WriteLine("You Number is more 10 digit");
            }
            for (int i=0; i < n; i++)
            {
                if (i < n / 2)
                {
                    Console.Write(num[i]);
                }
                else
                {
                    Console.Write("X");
                }
            }

        }
    }
}
