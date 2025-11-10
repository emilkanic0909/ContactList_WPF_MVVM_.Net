using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services.Dialogs
{
    class StandardFileDialogService : IFileDialogService
    {
        public string OpenFile()
        {
            var dialog = new OpenFileDialog
            {
                Title = "open JSON",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = ".json",
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = false,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
        public string SaveFile()
        {
            var dialog = new SaveFileDialog {
                Title = "save JSON",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = ".json",
                AddExtension = true,
                OverwritePrompt = true,
                CheckPathExists = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                FileName = "data.json"
            };
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
    }
}
