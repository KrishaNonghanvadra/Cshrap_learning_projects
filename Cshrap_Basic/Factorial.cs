using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class Factorial
    {
        public static void CalculateFactoiral()
        {
            Console.WriteLine("Enter a number to calculate its factorial: ");
            int num = Convert.ToInt32(Console.ReadLine());

            int i;
            int fact = 1;

            for (i = 1; i <= num; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("Factorial of " + num + " is :" + fact);
            Console.ReadLine();
        }
    }
}
