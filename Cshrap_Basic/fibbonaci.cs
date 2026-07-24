using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class fibbonaci
    {
        public static void print_element()
        {
            Console.WriteLine("Enter the number of element :");
            int num = Convert.ToInt32(Console.ReadLine());
            int n1 = 0; int n2 = 1;
            Console.Write(n1+ " " + n2 + " ");

            for(int i = 2; i< num; i++)
            {
                int n3 = n1 + n2;
                Console.Write(n3 + " ");

                n1 = n2;
                n2 = n3;
            }
        }
    }
}
