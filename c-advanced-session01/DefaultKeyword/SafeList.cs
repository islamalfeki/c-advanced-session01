using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.DefaultKeyword
{
    internal class SafeList<T>
    {
        private List<T> values = new();

        public void Add(T value) => values.Add(value);

        public T GetAt(int index)
        {
            if (index >= 0 && index < values.Count)
                return values[index];
            else
                return default(T);
        }
    }
}
