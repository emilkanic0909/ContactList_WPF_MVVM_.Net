using Softing_AdressBuch_Khusainov.Core;
using Softing_AdressBuch_Khusainov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Softing_AdressBuch_Khusainov.Tests.Models
{
    internal class ContactTest
    {

        [Test]
        public void SerializeEmpty_Deserialize()
        {
            Contact contact = new Contact();
            string json = JsonSerializer.Serialize(contact);

            Contact newContact = JsonSerializer.Deserialize<Contact>(json);

            Assert.That(newContact.Name, Is.EqualTo(contact.Name));
            Assert.That(newContact.FamilyName, Is.EqualTo(contact.FamilyName));
            Assert.That(newContact.Address, Is.EqualTo(contact.Address));
        }

        [Test]
        public void SerializeSecondConstructor_Deserialize()
        {
            Contact contact = new Contact("Name", "Family");
            string json = JsonSerializer.Serialize(contact);

            Contact newContact = JsonSerializer.Deserialize<Contact>(json);

            Assert.That(newContact.Name, Is.EqualTo(contact.Name));
            Assert.That(newContact.FamilyName, Is.EqualTo(contact.FamilyName));
            Assert.That(newContact.Address, Is.EqualTo(contact.Address));
        }

        [Test]
        public void SerializeInline_Deserialize()
        {
            Contact contact = new Contact() {Name = "Name", FamilyName="Family", Address="Address" };
            string json = JsonSerializer.Serialize(contact);

            Contact newContact = JsonSerializer.Deserialize<Contact>(json);

            Assert.That(newContact.Name, Is.EqualTo(contact.Name));
            Assert.That(newContact.FamilyName, Is.EqualTo(contact.FamilyName));
            Assert.That(newContact.Address, Is.EqualTo(contact.Address));
        }
    }
}
