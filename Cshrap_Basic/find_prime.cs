using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class find_prime
    {
        public static void prime()
        { 
            
            Console.Write("enter a number :");
            int a = Convert.ToInt16(Console.ReadLine());

            if (a == 2)
            {
                Console.WriteLine("Number is prime number");
            }
            bool is_prime = false;
            for(int i = 2; i < a/2; i++)
            {
                if (a % i == 0)
                {
                    is_prime = true;
                    break;
                }
            }
            if (is_prime)
            { 
                Console.WriteLine("Number is Not a prime Number");
            }
            else
            {
                Console.WriteLine("Number is a prime Number");
            }

        }
    }
}
