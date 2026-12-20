using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.MultipleConstraints
{
    internal class Box<T> where T : class , IComparable , new()
    {
        // T can only be reference type , can use CompareTo from IComparable and can have parameterless CTOR
        public T Create() => new T();

    }
}
