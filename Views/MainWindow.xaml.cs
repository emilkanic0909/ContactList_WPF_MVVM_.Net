using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services.Dialogs;
using Softing_AdressBuch_Khusainov.Services.Facade;
using Softing_AdressBuch_Khusainov.Services.Storages;
using Softing_AdressBuch_Khusainov.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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

            var facade = new JSONFileHandlerFacade<Contact>(
            new StandardFileDialogService(),
            new JSONFileStorageService<Contact>()
            );
            DataContext = new ListViewModel(facade);
        }

        private void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is not TextBox)
                Keyboard.ClearFocus();
        }
    }
}