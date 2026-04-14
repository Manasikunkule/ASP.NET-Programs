using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace New_Practice
{
    internal class Program
    {
        class person
        {
            public string name;
            
            public void showname()
            {
                Console.WriteLine("name is " + name);
            }

        }
        class student:person
        {
            public int id;

            public void showid()
            {
                Console.WriteLine("id is " + id);
            }

        }


        static void Main(string[] args)
        {
            student s = new student();
            s.id = 1;
            s.name = "manasi";

            s.showname();
            s.showid();

        }
    }
}
