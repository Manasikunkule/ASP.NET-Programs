using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Letter_Count
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the string");
            string str = Console.ReadLine();

            int[] count = new int[26];

            for (int i = 0; i < str.Length; i++)
            {
                char ch = str[i];
                count[ch - 'a']++;
            }

            for (int i = 0; i < 26; i++)
            {
                if (count[i] > 0)
                {
                    char ch = (char)(i + 'a');
                    Console.WriteLine(ch + "=" + count[i] + ",");
                }

            }
        }
    }
}
