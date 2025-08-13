using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question3
{
    public static class Helpper
    {
        #region Greater 
        public static void Show_Greater(int x, int[] arr)
        {


            int count = 0;
            int i;
            for (i = 0; i < arr.Length; i++)

            {

                if (x < arr[i])
                {
                    count += 1;
                }

            }
        
            if (count > 0)
            {
                Console.WriteLine("There  Is  " + count + " Numbers Greater Than " + x);
            }
            else
            {
                Console.WriteLine("No Number Greater Than " + x);
            }
        } 
        #endregion
    }
}
