using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.ParameterLessConstructorContraint
{
    internal class NewConstraint<T> where T  : new()
    {
        public T Create() => new T();
    }
}
