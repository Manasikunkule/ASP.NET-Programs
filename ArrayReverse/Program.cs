using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayReverse
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] reverse = new int[5];
            Console.WriteLine("Enter 5 number");

            for (int i = 0; i < reverse.Length; i++)
            {
                reverse[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("your reverse is ::");
            for(int i= reverse.Length-1;i>=0;i--)
            {
                Console.WriteLine(reverse[i]);
            }

        }
    }
}
