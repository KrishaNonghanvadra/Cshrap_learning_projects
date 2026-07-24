using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class Sum_of_three
    {
        public static void CalculateSum()
        {
            Console.WriteLine("Enter First Number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter First Number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter First Number: ");
            int c = Convert.ToInt32(Console.ReadLine());

            int sum_res = sum(a, b, c);
            Console.WriteLine("Result of Given Three Numbers is: " + sum_res);

            int sub_res = sub(a, b, c);
            Console.WriteLine("Result of Given Three Numbers is: " + sub_res);

            int mul_res = mul(a, b, c);
            Console.WriteLine("Result of Given Three Numbers is: " + mul_res);

            double div_res = div(a, b, c);
            Console.WriteLine("Result of Given Three Numbers is: " + div_res);
        }
        static int sum(int x,int y, int z)
        {
            return x + y + z;
        }
        static int sub(int x,int y, int z)
        {
            return x - y - z;
        }
        static int mul(int x, int y, int z)
        {
            return x * y * z;
        }
        static double div(int x, int y, int z)
        {
            return x / y / z;
        }
    }
}
