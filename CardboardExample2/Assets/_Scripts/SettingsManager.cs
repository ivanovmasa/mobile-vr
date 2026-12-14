using System;
using UnityEngine;

public enum LocomotionMode { LookToWalk, FreeTeleport }

public class SettingsManager : PersistentSingleton<SettingsManager>
{
    private const string MusicVolumeKey = "MusicVolume";
    private const string EffectsVolumeKey = "EffectsVolume";
    private const string LocomotionModeKey = "LocomotionMode";
    private const string GazeToInteractDurationKey = "GazeToInteractDuration";
    private const string MinLookUpAngleKey = "MinLookUpAngle";

    public LocomotionMode Locomotion { get; private set; }
    public float MusicVolume { get; private set; }
    public float EffectsVolume { get; private set; } 
    public float GazeToInteractDuration { get; private set; }

    public float MinLookUpAngle { get; private set; }


    public event Action<LocomotionMode> LocomotionChanged;
    public event Action VolumeChanged;
    public event Action GazeToInteractDurationChanged;

    protected override void Awake()
    {
        base.Awake();
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        if (Instance != this) return;
        Load();
    }

    public void Load()
    {
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
        EffectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsVolumeKey, 1f));
        GazeToInteractDuration = Mathf.Clamp(PlayerPrefs.GetFloat(GazeToInteractDurationKey, 2f), 0.4f, 5f);
        MinLookUpAngle = Mathf.Clamp(PlayerPrefs.GetFloat(MinLookUpAngleKey, 35f), 20f, 60f);
        Locomotion = (LocomotionMode)PlayerPrefs.GetInt(LocomotionModeKey, (int)LocomotionMode.LookToWalk);
    }

    public void SetLocomotionMode(LocomotionMode mode)
    {
        Locomotion = mode;
        PlayerPrefs.SetInt(LocomotionModeKey, (int)mode);
        LocomotionChanged?.Invoke(mode);
        PlayerPrefs.Save();
    }

    public void ToggleLocomotion()
    {
        SetLocomotionMode(Locomotion == LocomotionMode.LookToWalk
            ? LocomotionMode.FreeTeleport
            : LocomotionMode.LookToWalk);
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Round(Mathf.Clamp01(volume) * 10f) / 10f;
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);   
        VolumeChanged?.Invoke();
        PlayerPrefs.Save();
    }

    public void SetEffectsVolume(float volume)
    {
        EffectsVolume = Mathf.Round(Mathf.Clamp01(volume) * 10f) / 10f;
        PlayerPrefs.SetFloat(EffectsVolumeKey, EffectsVolume);
        VolumeChanged?.Invoke();
        PlayerPrefs.Save();
    }

    public void SetGazeToInteractDuration(float duration)
    {
        GazeToInteractDuration = Mathf.Round(Mathf.Clamp(duration, 0.4f, 5f) * 10f) / 10f;
        PlayerPrefs.SetFloat(GazeToInteractDurationKey, GazeToInteractDuration);
        GazeToInteractDurationChanged?.Invoke();
        PlayerPrefs.Save();
    }

    public void SetMinLookUpAngle(float angle)
    {
        MinLookUpAngle = Mathf.Round(Mathf.Clamp(angle, 20f, 60f) * 10f) / 10f;
        PlayerPrefs.SetFloat(MinLookUpAngleKey, MinLookUpAngle);
        PlayerPrefs.Save();
    }

}
