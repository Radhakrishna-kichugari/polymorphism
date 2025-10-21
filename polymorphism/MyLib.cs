using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    //Polymorphism: one element with multiple functionalities or multiple behaviors. According the state of the element, that element expresses one of its behavior to the outside world.
//    It can be implemented on Constructors, Methods and operators
//Constructor Polymorphism/ Overloading
//Function/Method polymorphism / Overloading
//Operator Over loading

//Creation of more than one constructor or method with same name.

    internal class MyLib
    {
        public static void add(int a,int b)
        {
            Console.WriteLine("int a,int b"+(a+b));
        }
        public static void add(int a,int b,int c)
        {
            Console.WriteLine("int int int"+(a+b+c));
        }
        public static void add(int studentid,string studentname)
        {
            Console.WriteLine("int string "+(studentid+""+studentname));
        }
        public static void add(string studentname,int studentid)
        {
            Console.WriteLine("string int"+studentname+""+studentid);
        }
        public static void add(string firstname,string lastname)
        {
            Console.WriteLine("string string"+firstname+""+lastname);

        }
        public static void add(long a,long b)
        {
            Console.WriteLine("long long"+(a+b));
        }
        public static void add(double a,double b)
        {
            Console.WriteLine("double double"+(a+b));
        }
        public  static void add(float a,float b)
        {
            Console.WriteLine("float float"+(a+b));
        }
        public static void add(decimal a,decimal b)
        {
            Console.WriteLine("decimal decimal "+(a+b));
        }
        public static void add(bool a,bool b)
        {
            Console.WriteLine("bool bool "+(a+""+b));
        }
        public static void Add(int a,int b)
        {
            Console.WriteLine("based on case-int int"+(a+b));
        }


    }
}
