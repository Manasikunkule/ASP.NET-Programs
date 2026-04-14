using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayMaxNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] num = { 50, 60, 10, 05 };
            int max =num[0];

            for(int i=1;i<num.Length;i++)
            {
                if (num[i] > max)
                {
                    max = num[i];   
                }
            }
            Console.WriteLine(max);

        }
    }
}
