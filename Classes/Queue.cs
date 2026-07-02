using System;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class QueuePrioryty<TElement, TPrioryty> 
    {
        public TElement Element { get; }
        public TPrioryty Priority { get;}
        public QueuePrioryty(TElement element, TPrioryty priority)
        {
            Element = element;
            Priority = priority;
        }             
    }
    public class SimplePrioryty<TElement, TPriority> where TPriority : IComparable<TPriority>
    {
        private readonly List<QueuePrioryty<TElement, TPriority>> items = new();
        public int Count
        {
            get
            { return items.Count; }
        }
        public bool IsEmpty
        {
            get { return items.Count == 0; }
        }
        public void Enqueue(TElement element, TPriority priority)
        {
            var item = new QueuePrioryty<TElement, TPriority>(element, priority);
            items.Add(item);
        }
        private int GetHigthPryor()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException("Queue empty");
            }
            int higthPryor = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Priority.CompareTo(items[higthPryor].Priority) > 0)
                {
                    higthPryor = i;
                }
            }
            return higthPryor;
        }
        public TElement Dequeue()
        {
            int index = GetHigthPryor();
            var itemRemove = items[index];
            items.RemoveAt(index);
            return itemRemove.Element;
        }
        public TElement  Peek()
        {
            int index = GetHigthPryor();
            return items[index].Element;
        }
    }
}
