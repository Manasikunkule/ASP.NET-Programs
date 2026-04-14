using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_EvenOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] EvenOdd = new int[5];
            Console.WriteLine("enter five values");



            for (int i = 1; i < EvenOdd.Length; i++)
            {
                EvenOdd[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("your even odd is ");
            for (int i = 1; i < EvenOdd.Length; i++)
            {
                if (EvenOdd[i] % 2 == 0)
                {
                    Console.WriteLine("is even");
                }
                else
                {
                    Console.WriteLine("not odd");
                }
            }
        }
    }
}
