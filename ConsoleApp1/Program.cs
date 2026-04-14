using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter First number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter Second number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            multiply(num1, num2);
            subtract(num1, num2);

        }


        public static void multiply(int num1, int num2)
        {
            int c = num1 * num2;
            Console.WriteLine("multiplication is " + c);

        }

        public static void subtract(int num1, int num2)
        {
            int d = num1 - num2;
            Console.WriteLine("sub is " + d);


        }
    }
}

