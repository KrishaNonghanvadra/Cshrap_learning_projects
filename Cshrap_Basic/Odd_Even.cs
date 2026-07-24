using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class Odd_Even
    {
        public static void Even_odd()
        {
            Console.WriteLine("Enter A number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine("Given Number is Even");
            }
            else
            {
                Console.WriteLine("Given Number is Odd");
            }
            Console.ReadLine(); // Wait for user input before closing the console
        }
    }
}
