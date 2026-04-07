using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoLinq.model
{
    public class Bird
    {
        private string _name;
        private int _amount;
        private string _location;

        public Bird()
        {

        }
        public Bird(string name, int amount, string location)
        {
            _name = name;
            _amount = amount;
            _location = location;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }
        public string Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public override string ToString()
        {
            return $"{{{nameof(Name)}={Name}, {nameof(Amount)}={Amount.ToString()}, {nameof(Location)}={Location}}}";
        }
    }
}
