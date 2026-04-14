using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int fact;
            fact = 1;
            Console.WriteLine("Enter Number");
            int num = Convert.ToInt32(Console.ReadLine());

            for (int i =1; i <= num; i++)
            {
                fact = i * fact;
            }
               
            
            Console.WriteLine("number is " + fact);


        }
    }
}
