using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01.ConvarianceAndContravariance
{
    internal class AppleProvider : IBasket<Apple>
    {
        public Apple GetItem() => new Apple();

    }
}
