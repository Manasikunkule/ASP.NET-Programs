using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Addition_All
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] add = new int [5];
            for (int i = 0; i < add.Length; i++)
            {
            add[i]=Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("addition is ::");

            int sum = 0;
            for (int i = 0; i < add.Length; i++)
            {
                sum = sum + add[i];
            }

            Console.WriteLine(sum);

        }
    }
}
