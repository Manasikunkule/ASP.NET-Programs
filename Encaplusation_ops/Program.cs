using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encaplusation_ops
{
    internal class Program
    {


        class student
        {

           private int age;

            public void checkage(int a)
            {
                if(a>0)
                {
                    age = a;
                }
                else
                {
                    Console.WriteLine("invalide age" +age);
                }

               
            }
            public int showage()
            {
                return age;
            }

        }
        static void Main(string[] args)
        {

            student s1 = new student();
            s1.checkage(-5);
            s1.showage();

            Console.WriteLine("age is ::" + s1.showage());        


        }
    }
}
