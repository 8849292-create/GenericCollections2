using System;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class CirculQueue<T>
    {
        private readonly T[] Buffer;
        private int Start;
        private int End;
        private int Countelment;
        public CirculQueue(int capacity) 
        {
            if(capacity <= 0)
                throw new ArgumentException("Не должно быть меньше 0", nameof(capacity));
            Buffer = new T[capacity];
            Start = 0;
            End = 0;
            Countelment = 0;
        }
        public bool IsEmpty
        {
            get { return Countelment == 0; }
        }
        public int Count
        {
            get { return Countelment; }
        }
        public int Capacity
        {
            get { return Buffer.Length; }
        }
        public bool IsFull
        {
            get { return Countelment == Buffer.Length; }
        }
        public void Enqueue(T item)
        {
            if (IsFull)
                { throw new InvalidOperationException("Очередь заполнена"); } 
            Buffer[End] = item;
            End = (End + 1) % Buffer.Length;            
            Countelment++;
        }
        public T Dequeue()
        {
            if (IsEmpty)
            { throw new InvalidOperationException("Очередь пуста"); }

            T item = Buffer[Start];
            Buffer[Start] = default(T);
            Start = (Start + 1) % Buffer.Length;
            Countelment--;
            return item;
        }
        public T Peek()
        {
            if (IsEmpty)
            { throw new InvalidOperationException("Queue empty"); }
            return Buffer[Start];
        }
        public void Clear()
        {
            Array.Clear(Buffer, 0, Buffer.Length);
            Start = 0;
            End = 0;
            Countelment = 0;
        }
    }
}
