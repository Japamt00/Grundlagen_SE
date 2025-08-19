using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceFlyable
{
    internal class Vogel : IFlyable
    {
        public string Description
        {
            get { return "Vogel"; }
        }

        public string Fly()
        {
            return "flapp, flapp, flapp";
        }

    }
}
