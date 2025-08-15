using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Question02
{
    public class FixedSizeList<T>
    {
        public FixedSizeList(int capacity)
        {
            if (capacity < 0)
                throw new Exception("Invalid Negative capacity!!!!!!!!!!");
            Capacity = capacity;
            Count = 0;

            _list = new List<T>(capacity);
        }

        public readonly int Capacity;
        private int _Lastindex = -1;
        public int Count { get;set; }
        
       private List<T> _list;
        
        public void Add(T item)
        {
            if(item is null) throw new Exception("Invalid___Null__Reference!!!!");
            if (Count == Capacity)
            {
                throw new Exception("The List is Full!!!!!");
            }
            else
            {

                _list.Add(item);
                Count++;

            }

        }
        public void Add(params T[] item)
        {
            if(item is null) throw new Exception("Invalid___Null__Reference!!!!");
            for(int i=0; i<item.Length; i++)
            {
                if (Count == Capacity)
                {

                    throw new Exception("The List is Full!!!!!");
                }
                else
                {

                    _list.Add(item[i]);
                    Count++;
                }

            }
            

        }

        public T Get(int index)
        {
            if (index >= Count||index<0)
            {
                throw new Exception($"INDEX => {index} is____OUT____OF____RANGE");
            }
            else
            {
                return _list[index];
            }

        }
    }
}
