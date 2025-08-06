using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Advanced1
{
    public  class Range<T> where T : IComparable<T>,INumber<T>
    {
       

        public  T? MinValue { get; set; }
        public  T? MaxValue { get; set; }

        public  Range(T? minValue, T? maxValue)
        {
            if (minValue?.CompareTo(maxValue)>0)
            {
                Console.WriteLine("Min Value Cannot be greater than max value");
            }
            MinValue = minValue;
            MaxValue = maxValue;
        }

        public bool IsInRange(T Value)
        {
            return Value.CompareTo(MinValue) >= 0 && Value.CompareTo(MaxValue) <= 0;

        }

        public T Length()
        {
            return MaxValue-MinValue;
        }


    }
}
