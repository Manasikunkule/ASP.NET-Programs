using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForEachLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 20, 30, 10, 40 };
            foreach (int m in num) 
            {
                Console.WriteLine(m);
            }



        }
    }
}
