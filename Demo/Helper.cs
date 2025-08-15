using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public static class Helper <T>
    {
        public static void BubbleMethod<T>( T[]array ) where T : IComparable<T>
        {
            if( array is not null)
            {
                for( int i = 0; i < array.Length; i++)
                {
                    for ( int j = 0; j<array.Length -1-i; j++)
                    {
                        if (array[j].CompareTo( array[j+1])<0)
                        {
                            Swap<T>(ref array[j],ref array[j+1]);
                        }
                    }
                }
            }
        }

        public static int LinearSearch(T[] numbers, T value)
        {
            if (numbers?.Length <= 0)
                return -1;
            for (int i = 0; i < numbers.Length; i++) 
            {
                if (numbers[i].Equals(value))
                {
                    return i;
                }
               

            }
            return -1;
        }

        public static int LinearSearch<T>(T[] numbers, T value,IEqualityComparer<T> equalityComparer)
        {
            if (numbers?.Length <= 0)
                return -1;
            for (int i = 0; i < numbers.Length; i++) 
            {
                if (equalityComparer.Equals(numbers[i],value))
                {
                    return i;
                }
               

            }
            return -1;
        }


        ////generic method =>swap
        public static void Swap(ref T x , ref T y) //same Type
        {
           T temp = x;
            x = y;
            y = temp;

        }
        public static void Swap<T1,T2>(ref T1 x , ref T2 y) //different Types <type1,type2 >
        {
          

        }
        //public static void Swap(ref double x , ref double y)
        //{
        //   double temp = x;
        //    x = y;
        //    y = temp;

        //}
        //public static void Swap(ref Point x , ref Point y)
        //{
        //   Point temp = x;
        //    x = y;
        //    y = temp;

        //}
       

    }
}
