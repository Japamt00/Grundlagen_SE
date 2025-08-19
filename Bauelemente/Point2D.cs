

namespace Bauelemente
{
    /**
     * A two-dimensional point. 
     */
    class Point2D
    {
        public Point2D()
        {
            _x = 0;
            _y = 0;
        }

        public Point2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        #region Properties
        public int X
        {
            get 
            {
                return _x;
            }
            set
            {
                _x = value;
            }
        }

        public int Y
        {
            get
            {
                return _y;
            }
            set
            {
                _y = value;
            }
        }
        #endregion 

        private int _x;
        private int _y;
    }
}

