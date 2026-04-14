using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayUser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[5];

            Console.WriteLine("Enter Five Numbers");
            for (int i = 0; i < arr.Length; i++)

            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Array length");
            for(int i = 0;i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]); 
            }
        }
    }
}
