
using UnityEngine;
using UnityEngine.Audio;

public class BGMController : MonoBehaviour
{
    [Header("오디오")]
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioMixer audioMixer;

    private const string BGM_KEY = "BGMVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Start()
    {
        SetBGMVolume(PlayerPrefs.GetFloat(BGM_KEY, 0.8f));
        SetSFXVolume(PlayerPrefs.GetFloat(SFX_KEY, 0.8f));
    }

    public void SetBGMVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);

        audioMixer.SetFloat(
            "BGMVolume",
            Mathf.Log10(volume) * 20f
        );

        PlayerPrefs.SetFloat(BGM_KEY, volume);
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);

        audioMixer.SetFloat(
            "SFXVolume",
            Mathf.Log10(volume) * 20f
        );

        PlayerPrefs.SetFloat(SFX_KEY, volume);
    }

    // 배경음악 정지
    public void StopBGM()
    {
        if (bgmAudioSource != null)
        {
            bgmAudioSource.Stop();
        }
    }

    // 배경음악 재생
    public void PlayBGM()
    {
        if (bgmAudioSource != null)
        {
            bgmAudioSource.Play();
        }
    }
}
