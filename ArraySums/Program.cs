using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArraySums
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arr = { 10, 20, 30, 40 };
            int sum=0;

            for(int i = 0; i < arr.Length; i++)
            {
              sum = sum + arr[i];  
            }
            Console.WriteLine("sum " + sum);

        }
    }
}
