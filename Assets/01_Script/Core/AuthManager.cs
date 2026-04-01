using UnityEngine;

namespace EverRPG.Core
{
    /// <summary> 인증 매니저. MVP는 게스트 로그인. PlayerPrefs에 ID 저장, 자동 로그인 지원. </summary>
    public class AuthManager : MonoBehaviour
    {
        private const string GuestIdKey = "EverRPG_GuestId";
        private const string IsLoggedInKey = "EverRPG_IsLoggedIn";

        /// <summary> 현재 로그인된 유저 ID </summary>
        public string UserId { get; private set; }
        /// <summary> 로그인 상태 </summary>
        public bool IsLoggedIn { get; private set; }

        public System.Action<string> OnLoginSuccess;
        public System.Action OnLogout;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        /// <summary> 자동 로그인 시도. 저장된 게스트 ID가 있으면 자동 로그인. </summary>
        public bool TryAutoLogin()
        {
            if (PlayerPrefs.GetInt(IsLoggedInKey, 0) == 1)
            {
                string savedId = PlayerPrefs.GetString(GuestIdKey, "");
                if (!string.IsNullOrEmpty(savedId))
                {
                    UserId = savedId;
                    IsLoggedIn = true;
                    OnLoginSuccess?.Invoke(UserId);
                    return true;
                }
            }
            return false;
        }

        /// <summary> 게스트 로그인. 새 GUID 생성하여 저장. </summary>
        public void GuestLogin()
        {
            UserId = System.Guid.NewGuid().ToString();
            IsLoggedIn = true;

            PlayerPrefs.SetString(GuestIdKey, UserId);
            PlayerPrefs.SetInt(IsLoggedInKey, 1);
            PlayerPrefs.Save();

            OnLoginSuccess?.Invoke(UserId);
        }

        /// <summary> 로그아웃. 로그인 상태만 해제 (ID는 보존). </summary>
        public void Logout()
        {
            IsLoggedIn = false;
            PlayerPrefs.SetInt(IsLoggedInKey, 0);
            PlayerPrefs.Save();
            OnLogout?.Invoke();
        }

        /// <summary> 저장된 게스트 ID가 있는지 확인 (캐릭터 존재 여부 판단용). </summary>
        public bool HasSavedAccount()
        {
            return !string.IsNullOrEmpty(PlayerPrefs.GetString(GuestIdKey, ""));
        }
    }
}
