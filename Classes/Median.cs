using System;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class Median<T> where T : IComparable<T>
    {
        public object FindMedian(List<T> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("Cannot null or empty");
            }
            list.Sort();

            int num = list.Count;
            if (num % 2 == 1)
            {
                return list[num / 2];
            }
            if (typeof(T) == typeof(int) || typeof(T) == typeof(float) || typeof(T) == typeof(double))
            {
                double idx1 = Convert.ToDouble(list[num/2-1]);
                double idx2 = Convert.ToDouble(list[num / 2]);
                return (idx1 + idx2) / 2;               
            }
            return list[num / 2 - 1];            
        }        
    }
}
