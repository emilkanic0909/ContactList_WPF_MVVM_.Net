using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Models
{
    internal class Contact
    {
        public string Name { get; set; }
        public string FamilyName { get; set; }

        public Contact()
        {
            Name = string.Empty;
            FamilyName = string.Empty;
        }
        public Contact(string name, string familyName)
        {
            Name = name;
            FamilyName = familyName;
        }

    }
}
