using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MASTER_KEY = "BP_MasterVolume";
    private const string MUSIC_KEY = "BP_MusicVolume";
    private const string SFX_KEY = "BP_SFXVolume";
    private const string MASTER_PARAM = "MasterVolume";
    private const string MUSIC_PARAM = "MusicVolume";
    private const string SFX_PARAM = "SFXVolume";

    [SerializeField] private AudioMixer _audioMixer;

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    private void Awake()
    {
        Instance = this;

        MasterVolume = PlayerPrefs.GetFloat(MASTER_KEY, 0.8f);
        MusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 0.8f);
        SfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 0.8f);
    }

    private void Start()
    {
        ApplyVolume(MASTER_PARAM, MasterVolume);
        ApplyVolume(MUSIC_PARAM, MusicVolume);
        ApplyVolume(SFX_PARAM, SfxVolume);
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        ApplyVolume(MASTER_PARAM, MasterVolume);
        PlayerPrefs.SetFloat(MASTER_KEY, MasterVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        ApplyVolume(MUSIC_PARAM, MusicVolume);
        PlayerPrefs.SetFloat(MUSIC_KEY, MusicVolume);
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        ApplyVolume(SFX_PARAM, SfxVolume);
        PlayerPrefs.SetFloat(SFX_KEY, SfxVolume);
    }

    public void SaveSettings() => PlayerPrefs.Save();

    private void ApplyVolume(string parameter, float normalizedValue)
    {
        float decibels = -80f;
        if (normalizedValue > 0.0001f)
        {
            decibels = Mathf.Log10(normalizedValue) * 20f;
        }

        _audioMixer.SetFloat(parameter, decibels);
    }
}