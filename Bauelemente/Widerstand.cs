using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bauelemente
{
    class Widerstand : Bauelement
    {
        public Widerstand(double r, int x, int y, double preis) : base(x, y, preis)
        {
            _r = r; // nur eigene Member setzen
        }
        public double R
        {
            get 
            {
                return _r;
            }
            set 
            {
                _r = value;
            }
        }

        public override string GetElementSpecificValues()
        {
            string ret = "R=";
            ret += _r;
            ret += " Ω";
            ret += Environment.NewLine;
            return ret;
        }

        private double _r;
    }
}
