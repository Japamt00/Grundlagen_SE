using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace InterfaceFlyable
{
    internal class Flugzeug
    {
        
        public Flugzeug(string description)
        {
            _desc = description;
        }
        
        public string Description
        {
            get { return _desc; }
        }
        
       
        public string Fly()
        {
            return "Brum, brum, brum.";
        }y

        

        private string _desc;

    }
}
