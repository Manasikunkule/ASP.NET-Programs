using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Program
    {




        class student
        {
            int id;
            string name;
            

            public student()//same name as a class name.
            {
                name = "manasi";
                id = 1;
            }

            public void Display()
            {
                Console.WriteLine("name is :: " + name);
               Console.WriteLine("id is :: " +id);
            }
        }

        static void Main(string[] args)
        {
            student s1 = new student();
            s1.Display();

        }
    }
}
