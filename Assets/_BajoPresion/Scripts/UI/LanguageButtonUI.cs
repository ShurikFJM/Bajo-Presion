using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LanguageButtonUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _languageDropdown;

    private void Awake()
    {
        _languageDropdown.ClearOptions();
        _languageDropdown.AddOptions(new List<string> { "Español", "English" });
        _languageDropdown.onValueChanged.AddListener(HandleLanguageSelected);
    }

    private void Start()
    {
        LocalizationManager.Source.OnLanguageChanged += SyncDropdown;
        SyncDropdown();
    }

    private void OnDestroy()
    {
        _languageDropdown.onValueChanged.RemoveListener(HandleLanguageSelected);
        LocalizationManager.Source.OnLanguageChanged -= SyncDropdown;
    }

    private void HandleLanguageSelected(int index)
    {
        if (index == 0)
        {
            LocalizationManager.Source.SetLanguage("Spanish");
        }
        else
        {
            LocalizationManager.Source.SetLanguage("English");
        }
    }

    private void SyncDropdown()
    {
        int index = 1;
        if (LocalizationManager.Source.CurrentLanguage == "Spanish")
        {
            index = 0;
        }

        _languageDropdown.SetValueWithoutNotify(index);
        _languageDropdown.RefreshShownValue();
    }
}