using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_Palemdrone
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter string");
            string str = Console.ReadLine();

            string reverce = new string(str.Reverse().ToArray());

            if (str == reverce)
            {
                Console.WriteLine("palimdrome");

            }
            else
            {
                Console.WriteLine("not");
            }
        }
    }
}
