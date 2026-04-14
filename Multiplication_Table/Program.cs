using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplication_Table
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter the number");
            int num= Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("table is");

            for(int i =1; i<=10; i++)
            {
                
                Console.WriteLine( num + "*" + i + "=" + num * i);
            }

            //Console.WriteLine("table is :: " + num);

        }
    }
}
