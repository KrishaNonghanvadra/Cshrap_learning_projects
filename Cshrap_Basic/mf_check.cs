using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cshrap_Basic
{
    internal class mf_check
    {
        public static void m_f_check()
        {
            string name;
            char gender;

            Console.WriteLine("Enter  a name");
            name = Console.ReadLine();

            Console.WriteLine("Enter the gender (M/F): ");
            gender = Convert.ToChar(Console.ReadLine());

            if(gender == 'F' || gender == 'f')
            {
                Console.WriteLine("Mrs.");
            }
            else
            {
                Console.WriteLine("Mr.");
            }
            
        }
    }
}
