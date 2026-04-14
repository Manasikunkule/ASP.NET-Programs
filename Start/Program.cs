using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Start
{
    internal class Program
    {


        class car
        {
            public void vehical()
            {
                Console.WriteLine("car Started");            }
        }
        static void Main(string[] args)
        {
            car c1 = new car();
            c1.vehical();
        }
    }
}
