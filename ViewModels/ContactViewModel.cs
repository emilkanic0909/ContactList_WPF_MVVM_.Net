using Softing_AdressBuch_Khusainov.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.ViewModels
{
    internal class ContactViewModel : BaseViewModel
    {

        public readonly Contact _contact;

        public static event EventHandler? OnUpdate;

        public string Name { 
            get => _contact.Name;    
            set {  
                _contact.Name = value;
                OnPropertyChanged();
                OnUpdate?.Invoke(this, EventArgs.Empty);
            } 
        }

        public string FamilyName
        {
            get => _contact.FamilyName;
            set {
                _contact.FamilyName = value; 
                OnPropertyChanged();
                OnUpdate?.Invoke(this, EventArgs.Empty);
            }
        }
        public string Address
        {
            get => _contact.Address;
            set
            {
                _contact.Address = value;
                OnPropertyChanged();
                OnUpdate?.Invoke(this, EventArgs.Empty);
            }
        }

        public ContactViewModel(Contact contact)
        {
            this._contact = contact;
        }


    }
}
