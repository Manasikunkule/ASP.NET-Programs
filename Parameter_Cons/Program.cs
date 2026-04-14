using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameter_Cons
{
    internal class Program
    {

        class student
        {

            int id;
            string name;

            public student(int a,string b)
            {
                id = a;
                name = b;
            }

            public void Display()
            {
                Console.WriteLine("ID is  " + id + "  NAME IS  " + name);
            }

        }
        static void Main(string[] args)
        {
            student s1 = new student(10,"manasi");
            s1.Display();

            
        }
    }
}
