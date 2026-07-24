using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class patterns
    {
        public static void pattern1()
        {
            //1
            //2 3
            //4 5 6
            //7 8 9 10
            //11 12 13 14 15
            int count = 0;
            for(int i = 1; i< 6; i++)
            {
                for(int j = 1; j<=i; j++)
                {
                    count++;
                    Console.Write(count+ " ");
     
                }
                Console.WriteLine();
            }
        }
        public static void pattern2()
        {
            //1
            //1 2
            //1 2 3
            //1 2 3 4
            //1 2 3 4 5
            for (int i =1; i<=5; i++)
            {
                for(int j = 1; j<=i; j++) 
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }
        public static void pattern3()
        {
            //1
            //1 2
            //1 2 3
            //1 2 3 4
            //1 2 3 4 5
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
        public static void pattern4()
        {
             //        *
             //      * *
             //    * * *
             //  * * * *
             //* * * * *
             for(int i=1; i<=5; i++)
            {
                for(int j = 5; j >= i; j--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
        public static void pattern5()
        {
            //1
            //1 3
            //1 3 5
            //1 3 5 7
            //1 3 5 7 9
            int k = 1;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(k + " ");
                    k = k + 2;
                }
                k = 1; 
                Console.WriteLine();
            }
        }
        public static void pattern6()
        {
            int rows = 4;
            for(int i = 1; i<= rows; i++)
            {
                for(int j = 1; j<=rows-i; j++)
                {
                    Console.Write("  ");
                }
                for(int k = 1; k<=i; k++)
                {
                    Console.Write(" * ");
                }
                Console.WriteLine();
            }
        }

        public static void pattern7()
        {
            int rows = 4;
            int count = 1;
            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= rows - i; j++)
                {
                    Console.Write("  ");
                }
                for (int k = 1; k <= i; k++)
                {
                    Console.Write(" "+count+" ");
                    count++;
                }
                Console.WriteLine();
            }
        }
        public static void pattern8()
        {
            for(int i=1; i<=5; i++)
            {
                for(int j=1; j <= 5; j++)
                {

                }
                for(int k=1; k<=5; k++)
                {

                }
            }
        }
        public static void input_array()
        {
            int[] a = new int[5];
            int n = a.Length;
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter " + i + " th element : ");
                int ele = Convert.ToInt32(Console.ReadLine());

                a[i] = ele;
                sum = sum + ele;
            }

            Console.Write("[");
            for (int i = 0; i < n; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.WriteLine("]");

            Console.WriteLine("Sum of the Elements: " + sum);
            float avg = sum / n;
            Console.WriteLine("Aevrage of the Elements: " + avg);

            int min = a.Min();
            int max = a.Max();

            Console.WriteLine("Min of the Elements: " + min);
            Console.WriteLine("Max of the Elements: " + max);

        }
        public static void check_even_odd()
        {
            int[] number = { 1, 4, 2, 5, 6, 7, 8, 4, 5, 9 };
            int odd = 0; int even = 0;
            for(int i = 0; i < number.Length; i++)
            {
                Console.Write(number[i] + " ");
                if (number[i] % 2 == 0)
                {
                    even++;
                }
                else
                {
                    odd++;
                }
            }
            Console.WriteLine();
            Console.WriteLine("Even count: "+ even);
            Console.WriteLine("Odd count: " + odd);
        }
        public static void lar_secLar()
        {
            int[] numbber = { 15, 20, 47, 36, 20, 51, 86, 98, 45, 75 };
            int large = numbber[0];
            int seclar = numbber[0];
            for (int i = 1; i < numbber.Length; i++)
            {
                if (numbber[i] > large)
                {
                    seclar = large;
                    large = numbber[i];
                }
                else if (numbber[i] > seclar & numbber[i]!= large)
                {
                    seclar = numbber[i];
                }
            }
            Console.WriteLine("Largest number: " + large);
            Console.WriteLine("Secomd Largest number: " + seclar);
        }
    }
}
