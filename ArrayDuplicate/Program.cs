using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayDuplicate
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] duplicate = new int[5];
            Console.WriteLine("Enter 5 numbers");
             
            for (int i=0;i<duplicate.Length;i++)
            {
                duplicate[i]=Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine(":::::::::::::::::::::");

            for (int i=0;i<duplicate.Length;i++)
            {
                for (int j = i + 1; j < duplicate.Length; j++)
                {
                    if (duplicate[i] == duplicate[j]) 
                    {
                        Console.WriteLine("duplicate number is ::" + duplicate[i]);
                        break;
                    }
                   
                
                }

            }

        }
    }
}
