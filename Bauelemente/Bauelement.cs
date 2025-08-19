using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bauelemente
{
    class Bauelement
    {
        public Bauelement()
        {
            _position = new Point2D();
            _preis = 0.0;
        }

        public Bauelement(int x, int y, double preis)
        {
            _position = new Point2D(x, y);
            _preis = preis;
        }


        public double Preis
        {
            get 
            {
                return _preis;
            }
            set 
            {
                _preis = value;
            }
        }

        public Point2D Position
        {
            get
            {
                return _position;
            }
        }

        public string GetDescription()
        {
            return string.Format("Pos: ({0},{1}), Preis: {2}\n", _position.X, _position.Y, _preis);
        }

        public virtual string GetElementSpecificValues()
        {
            return "Keine spezifischen Werte";
        }
        
        protected double _preis;
        protected Point2D _position;
    }
}
