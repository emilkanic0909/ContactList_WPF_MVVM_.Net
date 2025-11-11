using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Tests.ViewModels
{
    internal class ContactViewModelTest
    {
        
        [Test]
        public void TestUpdate_AndSet()
        {
            Contact contact = new Contact();
            ContactViewModel viewModel = new ContactViewModel(contact);
            bool updateRaised = false;
            ContactViewModel.OnUpdate += (_, _) => updateRaised = true;

            viewModel.Name = "A";
            Assert.That(contact.Name, Is.EqualTo("A"));
            Assert.That(viewModel.Name, Is.EqualTo("A"));
            Assert.That(updateRaised, Is.True);

            updateRaised = false;
            viewModel.FamilyName = "B";
            Assert.That(contact.FamilyName, Is.EqualTo("B"));
            Assert.That(viewModel.FamilyName, Is.EqualTo("B"));
            Assert.That(updateRaised, Is.True);

            updateRaised = false;
            viewModel.Address = "C";
            Assert.That(contact.Address, Is.EqualTo("C"));
            Assert.That(viewModel.Address, Is.EqualTo("C"));
            Assert.That(updateRaised, Is.True);
        }

    }
}
