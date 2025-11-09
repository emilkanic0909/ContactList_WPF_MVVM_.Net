using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services
{
    interface IFileDialogService
    {
        public string Filter {  get;  }
        public string OpenFile();
        public string SaveFile();
    }
}
