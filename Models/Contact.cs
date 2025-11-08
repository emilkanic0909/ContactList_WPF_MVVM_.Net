using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Models
{
    internal class Contact
    {
        private string _name;
        private string _familyName;

        public string Name {
            get => _name; 
            set => _name = value; 
        }
        public string FamilyName { get => _familyName; 
            set => _familyName = value; }

        public Contact() {
            _name = string.Empty;
            _familyName = string.Empty;
        }

        public Contact(string name, string familyName)
        {
            this._name = name;
            this._familyName = familyName;
        }

    }
}
