using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Services.Storages
{
    class JSONFileStorageService<T> : IDataStorageService<T>
    {
        IEnumerable<T> IDataStorageService<T>.Load(string path)
        {
            if (!File.Exists(path)) return [];
            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            var result = JsonSerializer.Deserialize<IEnumerable<T>>(json, options);
            return result ?? Enumerable.Empty<T>();
        }

        bool IDataStorageService<T>.Save(IEnumerable<T> collection, string path)
        {
           var options = new JsonSerializerOptions{
               WriteIndented = true,
               PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var json = JsonSerializer.Serialize(collection, options);
            //try?
            File.WriteAllText(path, json);
            return true;
        }
    }
}
