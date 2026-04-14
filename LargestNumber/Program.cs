using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LargestNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter First number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Second number");
            int num2 = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter Second number");
            int num3 = Convert.ToInt32(Console.ReadLine());

            if(num1 > num2 && num1> num3)
            {
                Console.WriteLine("largest number is greater ::" + num1);

            }
            else if(num2 > num3 && num2 > num3) 
            {
                Console.WriteLine("largest number is greater ::" + num2);
            }
            else
            {
                Console.WriteLine("largest number is greater ::" + num3);
                    }

        }
    }
}
