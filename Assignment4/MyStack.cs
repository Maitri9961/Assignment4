using System;
using System.Collections.Generic;

namespace Assignment4
{
    public class MyStack<T>
    {
        private List<T> items = new List<T>();

        
        public void Push(T item)
        {
            items.Add(item);
        }

        
        public T Pop()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Stack is empty.");

            T value = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);
            return value;
        }

       
        public int Count()
        {
            return items.Count;
        }
    }
}
