using System.IO;
using System.Text.Json;
using Softing_AdressBuch_Khusainov.Services.Interfaces;

namespace Softing_AdressBuch_Khusainov.Services.Storages
{
    class JSONFileStorageService<T> : IDataStorageService<T>
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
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
            catch (Exception)
            {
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
            catch (Exception)
            {
                return false;
            }
            return true;
        }
    }
}
