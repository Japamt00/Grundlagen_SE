using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bauelemente
{
    class Kondensator : Bauelement
    {
        public Kondensator(double c, int x, int y, double preis) : base(x, y, preis)
        {
            _c = c; // nur eigene Member setzen
        }

        public double C
        {
            get
            {
                return _c;
            }
            set
            {
                _c = value;
            }
        }

        public override string GetElementSpecificValues()
        {
            string ret = "C=";
            ret += _c;
            ret += " Pikofarad";
            ret += Environment.NewLine;
            return ret;
        }

        private double _c;
    }
}
