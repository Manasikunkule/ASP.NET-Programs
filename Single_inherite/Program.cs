using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_inherite
{
    internal class Program
    {  

        class Animal
        {
            public void Eat()
            {
                Console.WriteLine("he is eating");
            }
        }

        class Dog:Animal 
        {
            public void Bark()
            {
                Console.WriteLine("he is barking");
            }

            public void Sleeping()
            {
                Console.WriteLine("he is sleeping");
            }
        }

        static void Main(string[] args)
        {
            Dog d =new Dog();
            d.Bark();
            d.Eat();
            d.Sleeping();

        }
    }
}
