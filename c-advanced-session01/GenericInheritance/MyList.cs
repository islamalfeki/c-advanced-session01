using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.GenericInheritance
{
    internal class MyList<T>
    {
        protected List<T> items = new List<T>();

        public void Add(T item) => items.Add(item);
        public int Count => items.Count;
    }
}
