using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palimdrome
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int num = 121;
            int temp = num;
            int reverse = 0;
            int remender;


        while(num >temp)
            {

                remender = num % 10;
                reverse = reverse * 10 + remender;
                num = num / 10;

            }
        if(temp ==reverse)
            {
                Console.WriteLine("palindrome");
            }
        else
            {
                Console.WriteLine("not");
            }

        }
    }
}
