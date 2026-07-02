using System;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class SwapGeneric
    {
        public string Name { get; set; }
        public SwapGeneric(string name) { Name = name; }

        public static void Swap<T> (ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}
