using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayHUD : MonoBehaviour
{
    [SerializeField] private PressureHull _pressureHull;
    [SerializeField] private SubmarinePlayer _player;

    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _pressurePercentText;
    [SerializeField] private Image _pressureFill;
    [SerializeField] private Image _staminaFill;

    [SerializeField] private Color _safePressureColor = Color.cyan;
    [SerializeField] private Color _dangerPressureColor = Color.red;

    private int _lastDisplayedSecond = -1;

    private void OnEnable()
    {
        _pressureHull.OnTimeChanged += HandleTimeChanged;
        _pressureHull.OnPressureChanged += HandlePressureChanged;
        _player.OnStaminaChanged += HandleStaminaChanged;
    }

    private void OnDisable()
    {
        _pressureHull.OnTimeChanged -= HandleTimeChanged;
        _pressureHull.OnPressureChanged -= HandlePressureChanged;
        _player.OnStaminaChanged -= HandleStaminaChanged;
    }

    private void HandleTimeChanged(float remainingTime)
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime);
        if (totalSeconds == _lastDisplayedSecond) return;

        _lastDisplayedSecond = totalSeconds;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        _timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void HandlePressureChanged(float normalizedPressure)
    {
        _pressureFill.fillAmount = normalizedPressure;
        _pressureFill.color = Color.Lerp(_safePressureColor, _dangerPressureColor, normalizedPressure);
        _pressurePercentText.text = $"{Mathf.RoundToInt(normalizedPressure * 100f)}%";
    }

    private void HandleStaminaChanged(float normalizedStamina)
    {
        _staminaFill.fillAmount = normalizedStamina;
    }
}