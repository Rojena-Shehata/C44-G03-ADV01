using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Question01
{
    public class Range<T> where T:IComparable<T>, ISubtractionOperators<T, T, T>
    {
        public Range(T minValue, T maxValue)
        {
            if (maxValue.CompareTo(minValue) >= 0)
            {
                MinValue = minValue;
                MaxValue = maxValue;
            }
            else
                Console.WriteLine("Invalid Input");
                
        }

        public T MinValue {  get; set; }
       public T MaxValue {  get; set; }

        public bool IsInRange(T value)
        {
            if(value is null)
                return false;
            if(value.CompareTo(MinValue)>=0)
                if(value.CompareTo(MaxValue)<=0)
                                    return true;
            return false;
        }
        
        public T Length()  
        {
            
                    return MaxValue-MinValue;
          
        }
    }
}
