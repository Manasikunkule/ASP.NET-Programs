using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Addition_Input
{
    internal class Program
    {

            static void Main(string[] args)
        {
            string name = "manasi";
            string reverce = "";


            for(int i= name.Length-1;i>=0;i--)
            {
                reverce += name[i];
            }
            Console.WriteLine("string is :: " + reverce);
        }
           
        }
    }
}
