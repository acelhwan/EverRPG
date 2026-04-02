using UnityEngine;
using System.Collections.Generic;

namespace EverRPG.Core
{
    /// <summary>
    /// 오디오 매니저. BGM과 SFX 재생을 관리.
    /// 맵별 BGM 전환, 스킬/타격/UI 효과음 재생.
    /// DontDestroyOnLoad로 씬 전환에도 유지.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        // 싱글톤 인스턴스
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        /// <summary> BGM 재생용 AudioSource </summary>
        [SerializeField] private AudioSource _bgmSource;
        /// <summary> SFX 재생용 AudioSource </summary>
        [SerializeField] private AudioSource _sfxSource;

        [Header("Volume")]
        /// <summary> BGM 볼륨 (0~1) </summary>
        [Range(0f, 1f)] [SerializeField] private float _bgmVolume = 0.7f;
        /// <summary> SFX 볼륨 (0~1) </summary>
        [Range(0f, 1f)] [SerializeField] private float _sfxVolume = 1f;

        [Header("BGM Fade")]
        /// <summary> BGM 전환 시 페이드 시간 (초) </summary>
        [SerializeField] private float _bgmFadeTime = 1f;

        /// <summary> 현재 재생 중인 BGM 클립 </summary>
        private AudioClip _currentBgm;

        private void Awake()
        {
            // 싱글톤 — 중복 인스턴스 제거
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            // 씬 전환 시에도 파괴되지 않도록 설정
            DontDestroyOnLoad(gameObject);

            // BGM용 AudioSource 자동 생성 (Inspector에서 미지정 시)
            if (_bgmSource == null)
            {
                _bgmSource = gameObject.AddComponent<AudioSource>();
                _bgmSource.loop = true;          // BGM은 반복 재생
                _bgmSource.playOnAwake = false;  // 자동 재생 비활성화
            }
            // SFX용 AudioSource 자동 생성 (Inspector에서 미지정 시)
            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.loop = false;         // SFX는 반복 재생 없음
                _sfxSource.playOnAwake = false;  // 자동 재생 비활성화
            }
        }

        /// <summary>
        /// BGM 재생. 같은 곡이면 무시. 다른 곡이면 크로스페이드 전환.
        /// </summary>
        /// <param name="clip">재생할 BGM 오디오 클립</param>
        public void PlayBGM(AudioClip clip)
        {
            // 이미 같은 곡이 재생 중이면 무시
            if (clip == _currentBgm) return;
            _currentBgm = clip;
            // 크로스페이드 코루틴 시작
            StartCoroutine(FadeBGM(clip));
        }

        /// <summary>
        /// BGM 정지. 페이드 아웃 후 정지.
        /// </summary>
        public void StopBGM()
        {
            // null을 전달하면 FadeBGM이 페이드 아웃만 수행
            StartCoroutine(FadeBGM(null));
            _currentBgm = null;
        }

        /// <summary>
        /// SFX 원샷 재생. 동시 재생 가능 (PlayOneShot).
        /// </summary>
        /// <param name="clip">재생할 SFX 오디오 클립</param>
        public void PlaySFX(AudioClip clip)
        {
            if (clip == null) return;
            // PlayOneShot은 이미 재생 중인 소리를 끊지 않고 동시 재생
            _sfxSource.PlayOneShot(clip, _sfxVolume);
        }

        /// <summary>
        /// 월드 위치에서 SFX 재생 (3D 공간음향).
        /// 스킬 착탄, 몬스터 타격 등 위치 기반 사운드에 사용.
        /// </summary>
        /// <param name="clip">재생할 SFX 오디오 클립</param>
        /// <param name="position">사운드가 발생할 월드 좌표</param>
        public void PlaySFXAtPosition(AudioClip clip, Vector3 position)
        {
            if (clip == null) return;
            // AudioSource.PlayClipAtPoint는 임시 GameObject를 생성하여 위치 기반 재생
            AudioSource.PlayClipAtPoint(clip, position, _sfxVolume);
        }

        /// <summary>
        /// BGM 볼륨 설정. 설정 UI 슬라이더에서 호출.
        /// </summary>
        /// <param name="volume">0~1 범위의 볼륨 값</param>
        public void SetBGMVolume(float volume)
        {
            _bgmVolume = Mathf.Clamp01(volume);
            // 현재 재생 중인 BGM에 즉시 반영
            if (_bgmSource != null)
                _bgmSource.volume = _bgmVolume;
        }

        /// <summary>
        /// SFX 볼륨 설정. 설정 UI 슬라이더에서 호출.
        /// </summary>
        /// <param name="volume">0~1 범위의 볼륨 값</param>
        public void SetSFXVolume(float volume)
        {
            // PlayOneShot 호출 시 이 값이 사용됨
            _sfxVolume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// BGM 크로스페이드 코루틴.
        /// 현재 BGM을 페이드 아웃 → 새 BGM을 페이드 인.
        /// </summary>
        /// <param name="newClip">새로 재생할 BGM 클립 (null이면 정지만 수행)</param>
        private System.Collections.IEnumerator FadeBGM(AudioClip newClip)
        {
            // === 페이드 아웃 구간 ===
            if (_bgmSource.isPlaying)
            {
                float startVolume = _bgmSource.volume;
                float elapsed = 0f;
                // 전체 페이드 시간의 절반 동안 볼륨을 0으로 줄임
                while (elapsed < _bgmFadeTime * 0.5f)
                {
                    elapsed += Time.deltaTime;
                    _bgmSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (_bgmFadeTime * 0.5f));
                    yield return null;
                }
                _bgmSource.Stop();
            }

            // === 페이드 인 구간 ===
            if (newClip != null)
            {
                _bgmSource.clip = newClip;
                _bgmSource.volume = 0f;
                _bgmSource.Play();

                float elapsed = 0f;
                // 전체 페이드 시간의 절반 동안 볼륨을 _bgmVolume까지 올림
                while (elapsed < _bgmFadeTime * 0.5f)
                {
                    elapsed += Time.deltaTime;
                    _bgmSource.volume = Mathf.Lerp(0f, _bgmVolume, elapsed / (_bgmFadeTime * 0.5f));
                    yield return null;
                }
                // 정확한 최종 볼륨으로 고정 (부동소수점 오차 방지)
                _bgmSource.volume = _bgmVolume;
            }
        }
    }
}
