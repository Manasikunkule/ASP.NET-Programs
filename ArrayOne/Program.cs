using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 10, 20, 30, 40 };
            for (int i =num.Length - 1 ; i >=0; i--)
            {
                Console.WriteLine(num[i]);
            }
        }
    }
}
