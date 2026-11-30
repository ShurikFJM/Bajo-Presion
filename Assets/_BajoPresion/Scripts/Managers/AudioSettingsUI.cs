using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    private void Start()
    {
        _masterSlider.SetValueWithoutNotify(AudioManager.Instance.MasterVolume);
        _musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
        _sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);

        _masterSlider.onValueChanged.AddListener(AudioManager.Instance.SetMasterVolume);
        _musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
        _sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSfxVolume);
    }

    private void OnDisable()
    {
        AudioManager.Instance.SaveSettings();
    }

    private void OnDestroy()
    {
        _masterSlider.onValueChanged.RemoveListener(AudioManager.Instance.SetMasterVolume);
        _musicSlider.onValueChanged.RemoveListener(AudioManager.Instance.SetMusicVolume);
        _sfxSlider.onValueChanged.RemoveListener(AudioManager.Instance.SetSfxVolume);
    }
}