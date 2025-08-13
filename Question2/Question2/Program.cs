using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Question2
{ 
//2.You are given an ArrayList containing a sequence of elements. try to reverse the order of elements
//    in the ArrayList in-place(in the same arrayList) without using the built-in Reverse.Implement 
//        a function that takes the ArrayList as input and modifies it to have the reversed order of elements.
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList ArrList = new ArrayList { 1,2,3,4,5,6,7,8,9,10};
            Console.WriteLine("-------------Print Array List before Reverse -------------");
            foreach (int i in ArrList)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-------------Print Array List After Reverse -------------");
            Helpper.Reverse_List(ArrList);
            Console.WriteLine("----------For Employee----------------");

            List<Employee> emps =new List<Employee>{ new Employee(1,"Ahmed",47,9000) ,
                                new Employee(2,"shreef",32,6000) ,
                                new Employee(3,"sami",55,12000) ,
                                new Employee(4,"osama",28,7000) ,
                                new Employee(5,"ali",36,11000)
            };
            Console.WriteLine("-------------Print  Employee List before Reverse -------------");
            foreach (Employee i in emps)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-------------Print  Employee List after Reverse -------------");
            Helpper.Reverse_List(emps);
            
           
        }
    }
}
