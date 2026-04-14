using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Program
    {

        class student
        {
            public void add(int a, int b)
            {
                Console.WriteLine(a + b);
            }

            public void add( int a, int b, int c)
            {
                Console.WriteLine(a + b + c);
            }

        }



        static void Main(string[] args)
        {
            student s = new student();
            s.add(10,20);
            s.add(10, 20, 30);
        }
    }
}
