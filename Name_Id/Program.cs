using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Name_Id
{
    internal class Program
    {

        class student
        {

            string name;
            int id;

         public void Enter()
            {
                Console.WriteLine("Enter name");
                name = Console.ReadLine();
                Console.WriteLine("enter id");
                id = Convert.ToInt32(Console.ReadLine());
            }
         public void Display()
            {
                Console.WriteLine("name is ::" + name);
                Console.WriteLine("id is ::" + id);
            }

        }


        static void Main(string[] args)
        {
            student s1 = new student();
            s1.Enter();
            s1.Display();


        }
    }
}
