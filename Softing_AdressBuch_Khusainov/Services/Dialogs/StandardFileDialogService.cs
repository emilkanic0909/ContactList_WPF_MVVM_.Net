using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services.Dialogs
{
    class StandardFileDialogService : IFileDialogService
    {
        readonly string directory = Directory.GetParent(AppContext.BaseDirectory)
        ?.Parent?.Parent?.Parent?.Parent?.FullName ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        public string OpenFile()
        {
            var dialog = new OpenFileDialog
            {
                Title = "open JSON",
                Filter = "JSON files (*.json)|*.json",
                DefaultExt = ".json",
                CheckFileExists = true,
                CheckPathExists = true,
                Multiselect = false,
                InitialDirectory = directory
            };
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
        public string SaveFile()
        {
            var dialog = new SaveFileDialog {
                Title = "save JSON",
                Filter = "JSON files (*.json)|*.json",
                DefaultExt = ".json",
                AddExtension = true,
                OverwritePrompt = true,
                CheckPathExists = true,
                InitialDirectory = directory,
                FileName = "test.json"
            };
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
    }
}
