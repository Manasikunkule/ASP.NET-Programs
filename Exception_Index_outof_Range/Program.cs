using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_Index_outof_Range
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                int[] arr= {1,2,3,4,5};
                Console.WriteLine(arr[6]);
            }

            catch(IndexOutOfRangeException)
            {
                Console.WriteLine("index out of range");
            }

        }
    }
}
