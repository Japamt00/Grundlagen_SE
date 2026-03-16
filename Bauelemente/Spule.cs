using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bauelemente
{
    class Spule : Bauelement
    {
        public Spule(double l, int x, int y, double preis) : base(x, y, preis)
        {
            _l = l; // nur eigene Member setzen
        }
        public double L
        {
            get
            {
                return _l;
            }
            set
            {
                _l = value;
            }
        }


        public override string GetElementSpecificValues()
        {
            string ret = "L=";
            ret += _l;
            ret += " Mikrohenry";
            ret += Environment.NewLine;
            return ret;
        }

        private double _l;
    }
}
