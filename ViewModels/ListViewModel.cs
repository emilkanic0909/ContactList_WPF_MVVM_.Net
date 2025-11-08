using Softing_AdressBuch_Khusainov.Core;
using Softing_AdressBuch_Khusainov.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Softing_AdressBuch_Khusainov.ViewModels
{
    internal class ListViewModel : BaseViewModel, INotifyCollectionChanged
    {
        private ContactViewModel? _selectedContact;
        private string _searchText;
        public DelegateCommand DeleteCommand { get; }
        public DelegateCommand CreateCommand { get; }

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
        public ObservableCollection<ContactViewModel> Contacts { get; set; } = new ObservableCollection<ContactViewModel>()
        {
        new ContactViewModel(new Contact("ABC", "CDE")), 
        new ContactViewModel (new Contact("Emil", "KH"))
        };
        public event NotifyCollectionChangedEventHandler? CollectionChanged;
        public ICollectionView ContactsView { get; }
        public ListViewModel() {
            DeleteCommand = new DelegateCommand(deletion,CanDelete);
            CreateCommand = new DelegateCommand(creation, CanAdd);
            ContactsView = CollectionViewSource.GetDefaultView(Contacts);
            ContactsView.Filter = Filter;
        }

        private bool Filter(object obj)
        {
            if (obj is not ContactViewModel contact) return false;
            if (String.IsNullOrEmpty(SearchText)) return true;

            return contact.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) 
                || contact.FamilyName.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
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

        private bool CanDelete(object? parameter)
        {
            return true;
        }
        private bool CanAdd(object? parameter) {
            return true;
        }
    }
}
