using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter string");
            string str = Console.ReadLine();

            string rev = "";

            for(int i = str.Length - 1; i>=0; i--)
            {
                rev = rev + str[i];
            }
            
        }
    }
}
