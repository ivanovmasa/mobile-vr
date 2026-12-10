using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private TMP_Text tutorialText;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject settingsButton;

    public void CloseTutorial()
    {
        gameObject.SetActive(false);
        settingsButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void NextPage()
    {
       // if (videoPlayer.isPlaying)
       // {
          //  videoPlayer.Pause();
            tutorialText.text = "This is the end of the tutorial. You can now close it and start playing!";
       // }
    }

    public void PreviousPage()
    {
       // if (!videoPlayer.isPlaying)
       // {
       //     videoPlayer.Play();
            tutorialText.text = "Welcome to the tutorial! In this tutorial, you will learn how to play the game and use the controls.";
       // }
    }

}


