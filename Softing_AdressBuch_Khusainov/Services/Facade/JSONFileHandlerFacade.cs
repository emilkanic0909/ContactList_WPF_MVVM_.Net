using Softing_AdressBuch_Khusainov.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services.Facade
{
    class JSONFileHandlerFacade<T>
    {
        private readonly IFileDialogService _fileDialogService;
        private readonly IDataStorageService<T> _storageService;

        public JSONFileHandlerFacade(IFileDialogService fileDialogService, IDataStorageService<T> storageService){
            this._fileDialogService = fileDialogService;
            this._storageService = storageService;    
        }

        public IEnumerable<T> Load()
        {
            string path = _fileDialogService.OpenFile();
            if(!string.IsNullOrEmpty(path)) return _storageService.Load(path);
            return Enumerable.Empty<T>(); ;
        }

        public bool Save(IEnumerable<T> collection)
        {
            string path = _fileDialogService.SaveFile();
            if (!string.IsNullOrEmpty(path)) return _storageService.Save(collection, path);
            return false;
        }
    }
}
