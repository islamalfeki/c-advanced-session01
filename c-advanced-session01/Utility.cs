using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    internal static class Utility
    {
        public static void Swap<T> (ref T a ,ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}
