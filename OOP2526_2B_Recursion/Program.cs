using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2526_2B_Recursion
{
    /// <summary>
    /// 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 c1 = new Class1();
            Class1 c2 = new Class1();
            c1.x = 1;
            Console.WriteLine(c2.x);

            c2.SetY(5);
            Console.WriteLine(c2.GetY());

            //Class1[] things = new Class1[100];
            //for(int x = 0; x < things.Length; x++) 
            //    things[x] = new Class1();
        }

        static void Thing(int count = 0)
        {
            count++;
            Console.WriteLine(count);
            Thing(count);
        }
    }
}
