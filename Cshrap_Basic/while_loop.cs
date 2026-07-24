using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class while_loop
    {
        public static void Table()
        {
            int number, i, result;

            Console.WriteLine("Enter a number for Table: ");
            number = Convert.ToInt32(Console.ReadLine());

            i = 1;
            while (i <= 10) 
            {
                result = number * i;
                Console.WriteLine(number + " * " + i + " = " + result);
                i++;
            }
        }
    }
}
