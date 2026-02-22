using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kalk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToChar(Console.ReadLine());

            if (c == '+')
            {
                Console.WriteLine(a + b);
            }
            if (c == '-')
            {
                Console.WriteLine(a - b);
            }
            if (c == '*')
            {
                Console.WriteLine(a * b);
            }
            if (c == '/')
            {
                Console.WriteLine(a / b);
            }
        }
    }
}
