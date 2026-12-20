using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.GenericInheritance
{
    internal class IntList : MyList<int>
    {
        public int Sum()
        {
            int sum = 0;
            foreach(int item in items)
            {
                sum += item;
            }
            return sum;
        }
    }
}
