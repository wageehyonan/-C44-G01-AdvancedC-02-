using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bubble_sort
{
    public static class BSort<T> where T: IComparable<T>,IComparer<T>
    {
        ///comparable
        public  static void  Bubble_sort(T[] arr)
        { 
        for (int i=0;i<arr.Length;i++)
            {
                for (int j=0;j<arr.Length-i-1;j++)
                {
                    //if (arr[j] > arr[j+1])
                        if (arr[j].CompareTo( arr[j + 1])>0)
                        {
                        T swap=arr[j];
                        arr[j]=arr[j+1];
                        arr[j+1]=swap;
                    }
                  }

            }
         }

        ////////////////////// comparer
        public static void Bubble_sort(T[] arr,IComparer<T> comparer)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    //if (arr[j] > arr[j+1])
                    if (comparer.Compare(arr[j],arr[j + 1]) > 0)
                    {
                        T swap = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = swap;
                    }
                }

            }
        }





    }
}
