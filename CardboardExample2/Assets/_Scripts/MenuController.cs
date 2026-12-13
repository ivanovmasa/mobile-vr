using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private SettingsFunctions settingsFunctions;
    [SerializeField] private GameObject tutorial;

    private bool isFirstTime = true;

    private void OnEnable()
    {
        Time.timeScale = 0f;
        settingsButton.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void OpenSettings()
    {
        settingsFunctions.OpenedFromMenu = true;
        settings.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Play()
    {
        gameObject.SetActive(false);

        if (PlayerPrefs.GetInt("TutorialSeen", 0) == 0)
            tutorial.SetActive(true);
        else
        {
            Time.timeScale = 1f;
            settingsButton.SetActive(true);
        }
    }
}
