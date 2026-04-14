using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.WriteLine("Enter first number");
                int a= Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter second number");
                int b= Convert.ToInt32(Console.ReadLine());

                int c = a / b;

                Console.WriteLine("c ::"+c);

            }

            catch (DivideByZeroException) 
            {

                Console.WriteLine("divide by zero");
            }
               
            

        }
    }
}
