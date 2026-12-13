using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private GameObject[] pages;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private ButtonController previousBtn;
    [SerializeField] private ButtonController nextBtn;

    private int current;

    public void OnEnable()
    {
        current = 0;
        ShowPage(current);
    }

    public void CloseTutorial()
    {
        if(PlayerPrefs.GetInt("TutorialSeen", 0) == 0)
        {
            PlayerPrefs.SetInt("TutorialSeen", 1);
            PlayerPrefs.Save();
        }
        gameObject.SetActive(false);
        settingsButton.SetActive(true);
        Time.timeScale = 1f;
    }


    public void NextPage()
    {
        ShowPage(current + 1);
    }

    public void PreviousPage()
    {
        ShowPage(current - 1);
    }

    private void ShowPage(int index)
    {
        current = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == current);

        if (current > 0)
            previousBtn.SetDisabled(false);
        else
            previousBtn.SetDisabled(true);

        if(current < pages.Length - 1)
            nextBtn.SetDisabled(false);
        else
            nextBtn.SetDisabled(true);
    }

}


