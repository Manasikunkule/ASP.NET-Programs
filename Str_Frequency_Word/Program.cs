using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Str_Frequency_Word
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Word : ");
            string input = Console.ReadLine();

            int[] Arr = new int[256];

            for (int i = 0; i < input.Length; i++)
            { 
                char ch = input[i];
                Arr[ch] = Arr[ch] + 1;
            }

            Console.WriteLine("Frequency of Word is : ");

            for (int i = 0; i < 256; i++)
            { 
                if(Arr[i] > 0 )
                {
                    Console.WriteLine((char)i + "=" + Arr[i]);
                }
            }

        }
    }
}
