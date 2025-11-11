namespace Softing_AdressBuch_Khusainov.Models
{
    internal class Contact
    {
        public string Name { get; set; }
        public string FamilyName { get; set; }
        public string Address { get; set; }

        public Contact()
        {
            Name = string.Empty;
            FamilyName = string.Empty;
            Address = string.Empty;
        }
        public Contact(string name, string familyName)
        {
            Name = name;
            FamilyName = familyName;
            Address = string.Empty;
        }

    }
}
