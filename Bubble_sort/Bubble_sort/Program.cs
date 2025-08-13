
using System;
using System.Data;
using System.Security.Cryptography;

namespace Bubble_sort
{
    internal class Program
    {
          static void Main(string[] args)
        {
            //The Bubble Sort algorithm has a time complexity of O(n^2) in its worst and average cases, 
            //which makes it inefficient for large datasets.How we can optimise the Bubble Sort algorithm
            //And implement the code of this optimised bubble sort algorithm
            
            
            //int[] arr = new int[] { 5, 9, 7, 2, 3,0, 12 };
            // BSort<int>.Bubble_sort(arr);

            //foreach (int i in arr)
            //{
            //    Console.WriteLine(i);
            //}

            Console.WriteLine("---------------List Of Employee------------------------");
            Employee[] emps ={ new Employee(1,"Ahmed",47,9000) ,
                                new Employee(2,"shreef",32,6000) ,
                                new Employee(3,"sami",55,12000) ,
                                new Employee(4,"osama",28,7000) ,
                                new Employee(5,"ali",36,11000)
            };

            Console.WriteLine("---------------Sort by age------------------------");
            BSort<Employee>.Bubble_sort(emps);
           
            foreach (Employee emp in emps)
            {
                Console.WriteLine(emp);
            }
            Console.WriteLine("---------------Sort by name------------------------");
            BSort<Employee>.Bubble_sort(emps, new BS_name());
            foreach (Employee emp in emps)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
