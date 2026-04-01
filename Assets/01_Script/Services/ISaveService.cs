using EverRPG.Save;

namespace EverRPG.Services
{
    /// <summary> 세이브 서비스 인터페이스. MVP는 PlayerPrefs JSON, 이후 서버 DB로 교체. </summary>
    public interface ISaveService
    {
        /// <summary> 게임 데이터를 저장. </summary>
        void Save(SaveData data);

        /// <summary> 저장된 데이터를 불러온다. 없으면 null 반환. </summary>
        SaveData Load();

        /// <summary> 저장 데이터 존재 여부 확인. </summary>
        bool HasSave();

        /// <summary> 저장 데이터 삭제. </summary>
        void DeleteSave();
    }
}
