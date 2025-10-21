using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyLib.add(10, 20);
            MyLib.add(10, 20, 30);
            MyLib.add(101, "John");
            MyLib.add("Doe", 102);
            MyLib.add("Jane", "Smith");
            MyLib.add(10000000000, 20000000000);
            MyLib.add(10.5, 20.5);
            MyLib.add(10.5f, 20.5f);
            MyLib.add(100.5m, 200.5m);
            MyLib.add(true, false);
            MyLib.Add(15, 25); // Testing case sensitivity


            Console.ReadLine(); 
        }
    }
}
