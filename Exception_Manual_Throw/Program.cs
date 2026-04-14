using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_Manual_Throw
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.WriteLine("Enter the age");
                int a= Convert.ToInt32(Console.ReadLine());

                if(a<0)
                {
                    Console.WriteLine("Age is negative");
                }
                Console.WriteLine("valid age" + a);
            }

            catch(Exception e) 
            {
                Console.WriteLine(e.Message);
            }

        }
    }
}
