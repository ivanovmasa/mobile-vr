using System;
using TMPro;
using UnityEngine;

public class SettingsFunctions : MonoBehaviour
{
    [SerializeField] private TMP_Text musicFieldText;
    [SerializeField] private TMP_Text effectsFieldText;
    [SerializeField] private TMP_Text gazeFieldText;
    [SerializeField] private ButtonController walkingButton;
    [SerializeField] private ButtonController teleportButton;
    [SerializeField] private GameObject settings;

    private void OnEnable()
    {
        if (SettingsManager.Instance != null)
            RefreshTexts();
    }

    private void Start()
    {
        RefreshTexts();
    }

    public void ChangeMusicVolume(float amount)
    {
        float newVolume = SettingsManager.Instance.MusicVolume + amount;
        SettingsManager.Instance.SetMusicVolume(newVolume);
        RefreshTexts();
    }

    public void ChangeEffectsVolume(float amount)
    {
        float newVolume = SettingsManager.Instance.EffectsVolume + amount;
        SettingsManager.Instance.SetEffectsVolume(newVolume);
        RefreshTexts();
    }

    public void ChangeInteractionTime(float amount)
    {
        float newDuration = SettingsManager.Instance.GazeToInteractDuration + amount;
        SettingsManager.Instance.SetGazeToInteractDuration(newDuration);
        RefreshTexts();
    }

    private void RefreshTexts()
    {
        musicFieldText.text = Mathf.RoundToInt(SettingsManager.Instance.MusicVolume * 100) + "%";
        effectsFieldText.text = Mathf.RoundToInt(SettingsManager.Instance.EffectsVolume * 100) + "%";
        gazeFieldText.text = Math.Round(SettingsManager.Instance.GazeToInteractDuration, 1).ToString("F1") + "s";

        bool walking = SettingsManager.Instance.Locomotion == LocomotionMode.LookToWalk;
        walkingButton.SetDisabled(walking);    
        teleportButton.SetDisabled(!walking);

    }

    public void SetWalk()
    {
        SettingsManager.Instance.SetLocomotionMode(LocomotionMode.LookToWalk);
        RefreshTexts();
    }

    public void SetTeleport()
    {
        SettingsManager.Instance.SetLocomotionMode(LocomotionMode.FreeTeleport);
        RefreshTexts();
    }

    public void Recenter()
    {
        Google.XR.Cardboard.Api.Recenter();
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
        settings.SetActive(true);
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        gameObject.SetActive(true);
        settings.SetActive(false);
        Time.timeScale = 0f;
    }
}
