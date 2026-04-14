using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArraySum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            int[] array = { 10, 20, 30 };
            {
                for (int i = 0; i < array.Length; i++)
                {
                    sum = sum + array[i];
                }
                Console.WriteLine(sum);
            }

        }
    }
}
