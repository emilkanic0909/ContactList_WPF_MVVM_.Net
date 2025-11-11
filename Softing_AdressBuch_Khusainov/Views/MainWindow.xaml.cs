using System.Windows;
using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services.Dialogs;
using Softing_AdressBuch_Khusainov.Services.Facade;
using Softing_AdressBuch_Khusainov.Services.Storages;
using Softing_AdressBuch_Khusainov.ViewModels;

namespace Softing_AdressBuch_Khusainov.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var saveLoadFacade = new JSONFileHandlerFacade<Contact>(
            new StandardFileDialogService(),
            new JSONFileStorageService<Contact>()
            );
            DataContext = new ListViewModel(saveLoadFacade);
        }

    }
}