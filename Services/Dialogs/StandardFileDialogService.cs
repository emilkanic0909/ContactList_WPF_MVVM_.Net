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
        public string Filter => "json";

        

        public string OpenFile()
        {
            var dialog = new OpenFileDialog { 
            Title = "open JSON",
            DefaultExt = ".json",
            CheckFileExists = true,
            CheckPathExists = true};
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
        public string SaveFile()
        {
            var dialog = new SaveFileDialog {
                Title = "save JSON",
                DefaultExt = ".json"
            };
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.FileName : String.Empty;
        }
    }
}
