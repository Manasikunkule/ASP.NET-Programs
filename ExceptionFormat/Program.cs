using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionFormat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            try
            {
                Console.WriteLine("Enter number");
                a= Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("you have entered string");

            }
            catch (Exception ex) 
            {
                Console.WriteLine("value is ::"+ a);
            }

            finally
            {
                Console.WriteLine("end");
            }

        }
    }
}
