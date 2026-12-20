using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.BaseClassConstraint
{
    internal class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("barks......");
        }
    }
}
