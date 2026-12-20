using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.BaseClassConstraint
{
    internal class Zoo<T> where T : Animal
    {
        public void MakeSound(T sound) => sound.Speak();
    }
}
