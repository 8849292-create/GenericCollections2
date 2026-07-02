using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericCollections2.Classes
{
    public class Node<T>
    {
        public T Value { get; set; }
        public Node<T>? Next { get; set; }
        public Node(T value) 
        { 
            Next = null;
            Value = value;
        }
    }
    public class Linkedlist<T> : IEnumerable<T>
    {
        private Node<T>? startList;
        private int countList;
        public Linkedlist()
        {
            startList = null;
            countList = 0;
        }
        public int Count
        {
            get { return countList; }
        }
        public bool IsEmpty
        {
            get { return countList == 0; }
        }
        public void AddPrimum(T item)
        {
            var newNode = new Node<T>(item);
            newNode.Next = startList;
            startList = newNode;
            countList++;
        }
        public void AddEndList(T item)
        {
            var newNode = new Node<T>(item);
            if (startList == null)
            {
                startList = newNode;
            }
            else
            {
                Node<T>? current = startList;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            countList++;
        }
        public T RemovePrimum()
        {
            if (startList == null)
            {
                throw new InvalidOperationException("List Empty");
            }
            T value = startList.Value;
            startList = startList.Next;
            countList--;
            return value;
        }
        public bool RemoveElem(T item)
        {
            if (startList == null) return false;
            if (EqualityComparer<T>.Default.Equals(startList.Value, item))
            {
                startList = startList.Next;
                countList--;
                return true;
            }
            Node<T>? current = startList;
            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(startList.Value, item))
                {
                    current.Next = current.Next.Next;
                    countList--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
        public bool Contains(T item)
        {
            Node<T>? current = startList;
            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(startList.Value, item))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
        //public void Clear()
        //{
        //    startList = null;
        //    countList = 0;
        //}
        public T GetAt(int index)
        {
            if (index < 0 || index >= countList)
                throw new ArgumentOutOfRangeException(nameof(index));

            Node<T>? current = startList;
            for (int i = 0; i < index; i++)
            {
                current = current?.Next;
            }
            return current!.Value;
        }
        public IEnumerator<T> GetEnumerator()
        {
            Node<T>? current = startList;
            while (current != null)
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
