using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArraySumFirst_Third
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arr = { 35, 9, 10 };
            int sum = 0;

            for (int i = 0; i<arr.Length;i++)
            {
                sum = arr[0] + arr[2];
                //sum = sum+arr[i];
            }
            Console.WriteLine(sum);

        }
    }
}
