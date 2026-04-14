using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_Count_EvenOdd
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] count = new int[5];

            int Ecount = 0;
            int Ocount = 0;
            string manasi = "";

            Console.WriteLine("Enter 5 numbers");
            for(int i=0;i<count.Length;i++)
            {
                count[i]=Convert.ToInt32(Console.ReadLine());
            }


            Console.WriteLine("Your count is");
            int sum = 0;
             for(int i=0;i<count.Length;i++)
            {
                if (count[i] % 2==0)
                {
                   Ecount++;
                }
               
                else
                {
                   Ocount++;
                }
            }
            Console.WriteLine("even count is ::" + Ecount);
            Console.WriteLine("odd count is ::" + Ocount);
        }
    }
}
