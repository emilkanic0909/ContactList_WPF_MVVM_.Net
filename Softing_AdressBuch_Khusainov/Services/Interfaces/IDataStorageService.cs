namespace Softing_AdressBuch_Khusainov.Services.Interfaces
{
    interface IDataStorageService<T>
    {
        public IEnumerable<T> Load(string path);
        public bool Save(IEnumerable<T> collection, string path);

    }
}
