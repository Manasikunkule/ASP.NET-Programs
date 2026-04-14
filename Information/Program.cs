using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Information
{
    internal class Program
    {
        class Information
        {
            public void Show(String N, String C, int A)
            {
                Console.WriteLine("Your Name is : " + N);
                Console.WriteLine("Your City is : " + C);
                Console.WriteLine("Your age is : " + A);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your Name : ");
            String Name = Console.ReadLine();

            Console.WriteLine("Enter Your City : ");
            String City = Console.ReadLine();

            Console.WriteLine("Enter Your Age");
            int Age = Convert.ToInt32(Console.ReadLine());

            Information obj = new Information();
            obj.Show(Name, City, Age);

        }

    }
}
