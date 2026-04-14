using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Program
    {
        class Human
        {
            //public string name;
            public void Eating()
            {
                Console.WriteLine("she is eating");
            }

        }

        class Female: Human
        {
            public void sleeping()
            {
                Console.WriteLine("she is sleeping");
            }
        }


        static void Main(string[] args)
        {
            //Console.WriteLine("enter name");
            
            Female fe = new Female();
            fe.Eating();
            fe.sleeping();

            Human he = new Human();
            he.Eating();
        }
    }
}
