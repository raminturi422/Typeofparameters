using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typeofparameters
{
    internal class Program
    {
        class Myclass
        {
            internal void print(string s)
            {
                Console.WriteLine("Name is: " + s);
            }
            internal void print(int i)
            {
                Console.WriteLine("ID is : " + i);
            }
        }
        static void Main(string[] args)
        {
            Myclass obj = new Myclass();
            obj.print("ram");
            obj.print(101);
            Console.ReadLine();
        }
    }
}
