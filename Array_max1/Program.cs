using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_Max1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arr = { 10, 50, 30, 70, 1 };
            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }


            }
            Console.WriteLine("maximum value of array is :: " + max);


        }
    }
}
