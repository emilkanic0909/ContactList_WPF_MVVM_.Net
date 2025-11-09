using Softing_AdressBuch_Khusainov.Core;
using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services.Dialogs;
using Softing_AdressBuch_Khusainov.Services.Facade;
using Softing_AdressBuch_Khusainov.Services.Storages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace Softing_AdressBuch_Khusainov.ViewModels
{
    internal class ListViewModel : BaseViewModel, INotifyCollectionChanged
    {
        private ContactViewModel? _selectedContact;
        private string _searchText = "";
        public DelegateCommand DeleteCommand { get; }
        public DelegateCommand DeleteAllCommand { get; }
        public DelegateCommand CreateCommand { get; }
        public DelegateCommand SaveCommand { get; }
        public DelegateCommand LoadCommand { get; }
        public DelegateCommand SortCommand { get; }


        public JSONFileHandlerFacade<Contact> _facade;

        public ContactViewModel? SelectedContact
        {
            get => _selectedContact;
            set
            {
                SetProperty(ref _selectedContact, value);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                ContactsView.Refresh();
            }
        }

        private bool _isAscending = true;
        public bool IsAscending {
            get => _isAscending; 
            set
            {
                SetProperty(ref _isAscending, value);
            } 
        }
        
        public ObservableCollection<ContactViewModel> Contacts { get; set; } = new ObservableCollection<ContactViewModel>()
        {
        new ContactViewModel(new Contact("ABCDEFGHI", "ACBDGEFH")), 
        new ContactViewModel (new Contact("Emil", "KHusainov")),
        new ContactViewModel (new Contact("Tung", "Tung")),
        new ContactViewModel (new Contact("Ballerina", "Cappucina")),
        new ContactViewModel (new Contact("Crocodilo", "Bombardilo"))
        };
        public event NotifyCollectionChangedEventHandler? CollectionChanged;
        public ICollectionView ContactsView { get; }
        public ListViewModel() {
            DeleteCommand = new DelegateCommand(deletion,CanDelete);
            DeleteAllCommand = new DelegateCommand(deleteAll, CanDeleteAll);
            CreateCommand = new DelegateCommand(creation, CanAdd);
            SaveCommand = new DelegateCommand(save, (object? x) => true);
            LoadCommand = new DelegateCommand(load, CanLoad);
            SortCommand = new DelegateCommand(sort, (object? x) => true);

            ContactsView = CollectionViewSource.GetDefaultView(Contacts);
            ContactsView.Filter = Filter;
            ContactsView.SortDescriptions.Add(new SortDescription(nameof(Contact.Name), IsAscending ? ListSortDirection.Ascending : ListSortDirection.Descending));
            ContactViewModel.SomeUpdate += update;
         
            _facade = new JSONFileHandlerFacade<Contact>(new StandardFileDialogService(), new JSONFileStorageService<Contact>());
        }

        private void update(object? sender, EventArgs e)
        {
            ContactsView.Refresh();
        }

        private bool Filter(object obj)
        {
            if (obj is not ContactViewModel contact) return false;
            if (String.IsNullOrEmpty(SearchText)) return true;

            return contact.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) 
                || contact.FamilyName.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
        }

        private void sort(object? parameter)
        {
            IsAscending = !ContactsView.SortDescriptions.FirstOrDefault().Direction.Equals(ListSortDirection.Ascending);
            ContactsView.SortDescriptions.Clear();
            ContactsView.SortDescriptions.Add(new SortDescription(nameof(Contact.Name), IsAscending ? ListSortDirection.Ascending : ListSortDirection.Descending));
            ContactsView.Refresh();
        }
        private void deleteAll(object? parameter)
        {
            Contacts.Clear();
        }
        private void deletion(object? parameter)
        {
            if (SelectedContact != null)
            {
                Contacts.Remove(SelectedContact);
                SelectedContact = null;
            }
        }
        private void creation(object? parameter)
        {
            Contacts.Add(new ContactViewModel(new Contact()));
        }
        private void save(object? parameter)
        {
            bool result = _facade.Save(Contacts.Select(x=> x._contact).ToList());
            if (result) Contacts.Clear();
        }

        private void load(object? parameter)
        {
            IEnumerable<Contact> result= _facade.Load();
            foreach(Contact contact in result)
            {
                Contacts.Add(new ContactViewModel(contact));
            }
        }
        private bool CanDeleteAll(object? parameter)
        {
            return true;
        }
        private bool CanDelete(object? parameter)
        {
            return true;
        }
        private bool CanAdd(object? parameter) {
            return true;
        }
        private bool CanSave(object? parameter)
        {
            return true;
        }
        private bool CanLoad(object? parameter)
        {
            return true;
        }
    }
}
