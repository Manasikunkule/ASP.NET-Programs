using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_String_arrray
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter string");
            string str= Console.ReadLine();

            char[] arr = str.ToCharArray();
            Array.Reverse(arr);

            string reverse =new string(arr);

            Console.WriteLine(reverse);
        }
    }
}
