using UnityEngine;
using AcelRPG.Save;

namespace AcelRPG.Services
{
    public class LocalSaveService : ISaveService
    {
        private const string SaveKey = "AcelRPG_SaveData";

        public void Save(SaveData data)
        {
            string json = JsonUtility.ToJson(data, true);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public SaveData Load()
        {
            if (!HasSave()) return null;
            string json = PlayerPrefs.GetString(SaveKey);
            return JsonUtility.FromJson<SaveData>(json);
        }

        public bool HasSave()
        {
            return PlayerPrefs.HasKey(SaveKey);
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
        }
    }
}
