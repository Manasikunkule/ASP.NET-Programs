using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_With_Message
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                int num = Convert.ToInt32("abc");
            }

            catch(Exception ex) 
            {
                Console.WriteLine("error"+ex.Message);
            }

        }
    }
}
