using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvenOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Number");
            int num=Convert.ToInt32(Console.ReadLine());



            if (num % 2 == 0)
            {
                Console.WriteLine("Number is ::" +num  +" Which is Even");
            }
            else
            {
                Console.WriteLine("Number is ::" +num  +" Which is ODD");
            }

        }
    }
}
