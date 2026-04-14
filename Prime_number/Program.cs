using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Prime_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 2; i <= 100; i++)
            {
                bool prime = true;
                for (int j = 2; j <= i / 2; j++)
                {   
                    if(i % j == 0)
                    {
                        prime = false;
                        break;
                    }
                   
                }
                if (prime)
                {
                    Console.WriteLine("Prime Number is : " + i);
                }

            }
        }
    }
}
