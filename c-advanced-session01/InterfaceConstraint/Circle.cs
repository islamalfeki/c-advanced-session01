    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.InterfaceConstraint
{
    internal class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }


        public double Area()
        {
          return Math.PI * Radius * Radius  ;
        }
    }
}
