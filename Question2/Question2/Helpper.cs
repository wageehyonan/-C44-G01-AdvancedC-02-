using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question2
{
    static class Helpper
    {
        
        #region Array List Reverse
        public static void Reverse_List(ArrayList list)
        {
            ArrayList ArrList2 = new ArrayList();


            for (int i = list.Count - 1; i >= 0; i--)
            {
                ArrList2.Add(list[i]);

            }
            foreach (int i in ArrList2)
            {
                Console.WriteLine(i);
            }
        }
        #endregion


        #region  List Reverse  For Types
        public static void Reverse_List(List<Employee> list)
        {
            List<Employee> List2 = new List<Employee>();


            for (int i = list.Count - 1; i >= 0; i--)
            {
                List2.Add(list[i]);

            }
            foreach (Employee i in List2)
            {
                Console.WriteLine(i);
            }
            
        }
        #endregion
    }
}