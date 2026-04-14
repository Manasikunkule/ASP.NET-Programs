using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Copy_const
{
    internal class Program
    {

        class student
        {
            int id;
            string name;
            public student(int i,string n)
            {
                id = i;
                name = n;
            }

            public student(student s)
            {
                id = s.id;
                name = s.name;
            }

            public void Display()
            {
                Console.WriteLine("id    "+ id);
                Console.WriteLine("name   "+name);
            }
        }
        static void Main(string[] args)
        {
            student s1 = new student(101,"manasik");
            student s2 = new student(s1);
            s1.Display();
            s2.Display();


        }
    }
}
