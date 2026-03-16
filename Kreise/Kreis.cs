using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kreise
{
    class Kreis
    {
        public Kreis(double x, double y, double radius)
        {
            _x = x;
            _y = y;
            _radius = radius;
        }

        public Kreis(double r)
        {
            _radius = r;
        }

        public Kreis(int r)
        {
            _radius = r;
        }

        public Kreis(double x, double y)
        {
            _x = x;
            _y = y;
            _radius = 1;
        }

        public Kreis()
        {
        }

        #region Methoden ----------------------
        public void VerschiebeUmEinsNachRechts()
        {
            _x += 1.0;
        }

        public double BerechneUmfang()
        {
            double umfang = 2 * PI * _radius;
            return umfang;
        }
        private int ErmittleQuadrant()
        {


            if (_y >= 0) // y-Wert positiv
            {
                if (_x >= 0)
                {
                    return 1;
                }
                else
                {
                    return 2;
                }
            }
            else
            {
                if (_x >= 0)
                {
                    return 4;
                }
                else
                {
                    return 3;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void VerschiebeAnPosition(double x, double y)
        {
            _x = x;
            _y = y;
        }

        public bool IstMitteInQuadrant(int quadrant)
        {
            return quadrant == ErmittleQuadrant();
        }

        public bool Schneidet(Kreis andererKreis)
        {
            double dx = andererKreis._x - _x;
            double dy = andererKreis._y - _y;
            double abstand = Math.Sqrt(dx * dx + dy * dy);

            return abstand < _radius + andererKreis._radius;
        }

        public Kreis Dupliziere()
        {
            Kreis duplikat = new Kreis(_x, _y, _radius);
            return duplikat;
        }



        #endregion

        #region Properties
        // Property für den Radius
        public double Radius
        {
            get
            {
                return _radius;
            }

            set
            {
                _radius = value;
            }
        }


        #endregion

        private const double PI = 3.14;
        private double _radius;
        private double _x;
        private double _y;
    }
}