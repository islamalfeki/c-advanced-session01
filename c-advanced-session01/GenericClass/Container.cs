using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace c_advanced_session01.GenericClass
{
    internal class Container<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item) => items.Add(item);

        public T Get(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];
            else
                throw new ArgumentOutOfRangeException("Out Of Range");
        }

    }
}
