using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.StaticWithGenerics
{
    internal class Counter<T>
    {
        public static int Count { get; set; } = 0;
        public static void Increment() => Count++;
        public static void Reset() => Count = 0;
            

    }
}
