using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ststic_const
{
    internal class Program
    {

        class student

        {
            static student()
            {
                Console.WriteLine("static demo");
            }


        }
        static void Main(string[] args)
        {
            student s1 = new student();
            student s2 = new student();

        }
    }
}
