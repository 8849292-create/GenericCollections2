using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class Nodes<T>
    {
        public T Value { get;set; }
        public Nodes<T>? Next { get;set; }
        public Nodes<T>? Prev { get; set; }

        public Nodes(T value)
        {
            Value = value;
        }
    }
    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        private Nodes<T>? startList;
        private Nodes<T>? endlist;
        private int countList;

        public DoublyLinkedList()
        {
            startList = null;
            endlist = null;
            countList = 0;
        }
        public int Count { get { return countList; } }
        public bool IsEmpty => countList ==0;

        //в начало списка
        public void AddPrimumTwo(T item)
        {
            var newNode = new Nodes<T>(item);
            if (startList == null)
            {
                startList = newNode;
                endlist = newNode;
            }
            else
            {
                newNode.Next = startList;
                startList.Prev = newNode;
                startList = newNode;
            }
            countList++;
        }
        //в конец списка
        public void AddLast(T item)
        {
            var newNode = new Nodes<T>(item);
            if (endlist == null)
            {
                startList = newNode;
                endlist = newNode;
            }
            else
            {
                endlist.Next = newNode;
                newNode.Prev = endlist;
                endlist = newNode;
            }
                countList++;
        }
        public void AddAfter(Nodes<T> node, T item)
        {
            if (node == null || node.Next == null)
                throw new ArgumentException(nameof(node), "Node cannot null or last Node");
            var newNode = new Nodes<T>(item);

            newNode.Next = node.Next;
            newNode.Prev = node;
            node.Next = newNode;

            if (node.Next == null)
            {
                endlist = newNode;                
            }            
            countList++;
        }
        public bool Remove(T item)
        {
            if (IsEmpty) return false;
            Nodes<T>? current = startList;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, item))
                {
                    if (current.Prev != null)
                    {
                        current.Prev.Next = current.Next;
                    }
                    else
                    {
                        startList = current.Next;
                    }
                    if (current.Next != null)
                    {
                        current.Next.Prev = current.Prev;
                    }
                    else
                    {
                        endlist = current.Prev;
                    }
                    countList--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }        
        public IEnumerator<T> GetEnumerator()
        { 
            Nodes<T> current = startList;
            while(current !=null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
