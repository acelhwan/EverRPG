using AcelRPG.Save;

namespace AcelRPG.Services
{
    public interface ISaveService
    {
        void Save(SaveData data);
        SaveData Load();
        bool HasSave();
        void DeleteSave();
    }
}
