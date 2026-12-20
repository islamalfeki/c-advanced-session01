using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.InterfaceConstraint
{
    internal class AreaPrinter<T> where T : IShape
    {
        public void Print(T shape) => Console.WriteLine($"Area Of {shape.GetType().Name}: {shape.Area():F2}");
    }
}
