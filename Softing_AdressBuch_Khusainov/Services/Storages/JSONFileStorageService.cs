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
        public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNameCaseInsensitive = true,
                };
    IEnumerable<T> IDataStorageService<T>.Load(string path)
        {
            try
            {
                if (!File.Exists(path)) return Enumerable.Empty<T>();
                string json = File.ReadAllText(path);
                var result = JsonSerializer.Deserialize<IEnumerable<T>>(json, JsonOptions);
                return result ?? Enumerable.Empty<T>();
            }
            catch (Exception ex) {
                return Enumerable.Empty<T>();
            }
        }

        bool IDataStorageService<T>.Save(IEnumerable<T> collection, string path)
        {
            try
            {
                var json = JsonSerializer.Serialize(collection, JsonOptions);
                File.WriteAllText(path, json);
            }
            catch (Exception ex) {
                return false;
            }
            return true;
        }
    }
}
