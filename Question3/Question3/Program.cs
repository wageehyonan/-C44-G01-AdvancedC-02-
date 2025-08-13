using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Question3
{
    public class Program
    {
        //3. Given an array consists of numbers with size N and number of queries, in each query you will be given
        //    an integer X, and you should print how many numbers in array that is greater than  X.
        static void Main(string[] args)
        {
            bool flage, flage_no, flageq, flageqn;
            int[] arr;
            
            int size,q, x;

            #region Enter Size Of Array
            do
            {
                Console.WriteLine("Please Enter Size Of Array");
                flage = int.TryParse(Console.ReadLine(), out size);

                arr = new int[size];
            } while (!flage);
            #endregion


            #region Enter Array Elements
            for (int i = 0; i < arr.Length; i++)
            {
                do
                {
                    Console.WriteLine($"Enter Number {i}");
                    flage_no = int.TryParse(Console.ReadLine(), out arr[i]);

                } while (!flage_no);

            }
            #endregion
            /// no of qureies
            #region Enter Numbers OF Queries
            do
            {
                Console.WriteLine("Please Enter Number Of Queries");
                flageq = int.TryParse(Console.ReadLine(), out q);


            } while (!flageq);
            #endregion

            #region Enter Number Which You Want To Compare With Others Elements
            for (int iq = 0; iq < q; iq++)
            {
                do
                {
                    Console.WriteLine($"Enter Query {iq + 1} ");
                    flageqn = int.TryParse(Console.ReadLine(), out x);

                } while (!flageqn);
                Helpper.Show_Greater(x, arr);
            } 
            #endregion

           
        

        }
    }
}
