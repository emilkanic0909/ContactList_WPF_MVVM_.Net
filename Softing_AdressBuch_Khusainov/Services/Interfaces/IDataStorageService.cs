using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services.Interfaces
{
    interface IDataStorageService<T>
    {   
        //Format here?
        public IEnumerable<T> Load(string path);
        public bool Save(IEnumerable<T> collection, string path);

    }
}
