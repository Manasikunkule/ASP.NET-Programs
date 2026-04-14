using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Max_Num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] num = new int[5];
            int max = num[0];
           
            Console.WriteLine("enter the numbers");

            for (int i = 0; i < num.Length; i++)
            {
             num[i]= Convert.ToInt32(Console.ReadLine());
               
            }
            Console.WriteLine("max arraay number is");

            for (int i = 1; i < num.Length; i++)
            {
               // Console.WriteLine(num[i]);

             
                    if (max < num[i])
                    {
                     max = num[i];
                    }
               

            }
            Console.WriteLine(max);
        }
    }
}
