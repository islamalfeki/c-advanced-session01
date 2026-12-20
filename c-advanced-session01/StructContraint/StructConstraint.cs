using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.StructContraint
{
    internal class StructConstraint<T> where T : struct
    {
        public T Value { get; set; }           

    }
}
