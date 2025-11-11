using Moq;
using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services.Dialogs;
using Softing_AdressBuch_Khusainov.Services.Facade;
using Softing_AdressBuch_Khusainov.Services.Storages;
using Softing_AdressBuch_Khusainov.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Softing_AdressBuch_Khusainov.Tests.ViewModels
{
    internal class ListViewModelTest
    {

        [Test]
        public void Test_ForbiddenDesignConstructor()
        {
            Assert.Throws<InvalidOperationException>(() => { ListViewModel viewModel = new ListViewModel(); });
        }

        [Test]
        public void Test_Sort()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);
            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            Assert.That(viewModel.Contacts.Count, Is.EqualTo(0));

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "BB")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("C", "CC")));
            Assert.That(viewModel.IsAscending, Is.True);
            Assert.That(collectionChanged, Is.True);
            collectionChanged = false;

            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "B", Is.True);
            Assert.That(sorted[3].FamilyName == "CC" && sorted[3].Name == "C", Is.True);

            if(viewModel.SortCommand.CanExecute(null)) viewModel.SortCommand.Execute(null);
            Assert.That(viewModel.IsAscending, Is.False);
            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[3].FamilyName == "BB" && sorted[3].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "B", Is.True);
            Assert.That(sorted[0].FamilyName == "CC" && sorted[0].Name == "C", Is.True);
            Assert.That(collectionChanged, Is.False);

            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "AA")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("D", "DD")));
            Assert.That(collectionChanged, Is.True);

            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[5].FamilyName == "AA" && sorted[5].Name == "A", Is.True);
            Assert.That(sorted[4].FamilyName == "BB" && sorted[4].Name == "A", Is.True);
            Assert.That(sorted[3].FamilyName == "CC" && sorted[3].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "B", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "C", Is.True);
            Assert.That(sorted[0].FamilyName == "DD" && sorted[0].Name == "D", Is.True);
        }

        [Test]
        public void Test_Search()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);

            Assert.That(viewModel.Contacts.Count, Is.EqualTo(0));

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "BB")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("C", "CC")));
            Assert.That(viewModel.SearchText, Is.EqualTo(""));

            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "B", Is.True);
            Assert.That(sorted[3].FamilyName == "CC" && sorted[3].Name == "C", Is.True);
            
            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            viewModel.SearchText = "B";
            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "B", Is.True);
            Assert.That(collectionChanged, Is.False);

        }

        [Test]
        public void Test_Delete()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);

            Assert.That(viewModel.Contacts.Count, Is.EqualTo(0));
            Assert.That(viewModel.DeleteCommand.CanExecute(null), Is.False);

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "BB")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("C", "CC")));
            
            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "B", Is.True);
            Assert.That(sorted[3].FamilyName == "CC" && sorted[3].Name == "C", Is.True);

            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            //Check that Selected Contact is null and execution isnt possible
            Assert.That(viewModel.SelectedContact, Is.Null);
            Assert.That(viewModel.DeleteCommand.CanExecute(null), Is.False);

            //Delete some
            viewModel.SelectedContact = sorted[1];
            if (viewModel.DeleteCommand.CanExecute(null))viewModel.DeleteCommand.Execute(null);

            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "B", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "C", Is.True);
            Assert.That(collectionChanged, Is.True);
        }

        [Test]
        public void Test_DeleteAll()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);

            Assert.That(viewModel.Contacts.Count, Is.EqualTo(0));
            Assert.That(viewModel.DeleteAllCommand.CanExecute(null), Is.False);

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "BB")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("A", "CC")));
            viewModel.Contacts.Add(new ContactViewModel(new Contact("C", "CC")));
            
            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "BB" && sorted[0].Name == "A", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "A", Is.True);
            Assert.That(sorted[2].FamilyName == "CC" && sorted[2].Name == "B", Is.True);
            Assert.That(sorted[3].FamilyName == "CC" && sorted[3].Name == "C", Is.True);

            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            if (viewModel.DeleteAllCommand.CanExecute(null)) viewModel.DeleteAllCommand.Execute(null);

            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted.Count, Is.EqualTo(0));
            Assert.That(collectionChanged, Is.True);
        }

        [Test]
        public void Test_Create()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);

            Assert.That(viewModel.Contacts.Count, Is.EqualTo(0));
            Assert.That(viewModel.CreateCommand.CanExecute(null), Is.True);

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));
            
            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "CC" && sorted[0].Name == "B", Is.True);
            
            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            if (viewModel.CreateCommand.CanExecute(null)) viewModel.CreateCommand.Execute(null);

            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted.Count, Is.EqualTo(2));
            Assert.That(sorted[0].FamilyName == "" && sorted[0].Name == "", Is.True);
            Assert.That(sorted[1].FamilyName == "CC" && sorted[1].Name == "B", Is.True);
            Assert.That(collectionChanged, Is.True);
        }

        [Test]
        public void Test_Reset_Selected()
        {
            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
           new StandardFileDialogService(),
           new JSONFileStorageService<Contact>()
           );
            bool collectionChanged = false;
            ListViewModel viewModel = new ListViewModel(saveLoadFacade);

            Assert.That(viewModel.ResetSelectedCommand.CanExecute(null), Is.False);

            viewModel.Contacts.Add(new ContactViewModel(new Contact("B", "CC")));

            viewModel.Contacts.CollectionChanged += (_, _) => collectionChanged = true;

            List<ContactViewModel> sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted[0].FamilyName == "CC" && sorted[0].Name == "B", Is.True);
            
            viewModel.SelectedContact = sorted[0];
            if (viewModel.ResetSelectedCommand.CanExecute(null)) viewModel.ResetSelectedCommand.Execute(null);

            sorted = viewModel.ContactsView.Cast<ContactViewModel>().ToList();
            Assert.That(sorted.Count, Is.EqualTo(1));
            Assert.That(sorted[0].FamilyName == "CC" && sorted[0].Name == "B", Is.True);
            Assert.That(collectionChanged, Is.False);
            Assert.That(viewModel.SelectedContact, Is.Null);
        }

        [Test]
        public void Test_SaveLoad()
        {
            // implement Later (need to create Facade interface)
            Assert.That(true, Is.True);
        }

    }
}
