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

        public DelegateCommand DeleteCommand { get; }
        public DelegateCommand CreateCommand { get; }

        public ContactViewModel? SelectedContact { get; set; }
        public ObservableCollection<ContactViewModel> Contacts { get; set; } = new ObservableCollection<ContactViewModel>()
        {
        new ContactViewModel(new Contact("ABC", "CDE")), 
        new ContactViewModel (new Contact("Emil", "KH"))
        };
        public event NotifyCollectionChangedEventHandler? CollectionChanged;
        public CollectionViewSource ContactsView { get; }
        public ListViewModel() {
            DeleteCommand = new DelegateCommand(deletion,CanDelete);
            CreateCommand = new DelegateCommand(creation, CanAdd);
           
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
