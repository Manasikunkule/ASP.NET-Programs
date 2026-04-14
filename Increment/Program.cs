using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Increment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ans = 0;
            for (int i = 0;i<=10;i++)
            {
                ans=ans+i;
            }
            Console.WriteLine("addition " + ans);

        }
    }
}
