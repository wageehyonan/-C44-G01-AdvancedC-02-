using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bubble_sort
{
    public class BS_name : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            //return x?.Age.CompareTo(y?.Age)??-1 ;
            return x?.Name.CompareTo(y?.Name) ?? -1;

        }
    }
}
