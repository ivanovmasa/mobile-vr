using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaunchButton : MonoBehaviour
{

    [Header("Button Animation Settings")]
    [SerializeField] private float bttnspeed = 0.1f;
    [SerializeField] private float moveDist = 0.0025f;
    [SerializeField] private float buttonPressedTime = 0.1f;

    private bool isGazedAt = false;
    private float gazeDuration = 0f;
    private MeshRenderer meshRenderer;
    private bool moving;

    [Header("Button Colors")]
    [SerializeField] private Color defaultColor = Color.red;
    [SerializeField] private Color gazeColor = Color.yellow;

    [Header("Outside")]
    [SerializeField] private Transform outside;          
    [SerializeField] private float dropDistance = 600f;
    [SerializeField] private float launchDuration = 8f;

    [Header("Effects")]
    [SerializeField] private AudioClip launchAudio;
    [SerializeField] private float delayBeforeLiftoff = 2f;
    [SerializeField] private GameObject missionCompletePanel;

    [Header("Skybox")]
    [SerializeField] private float skyboxPitch = 30f;

    private bool launched;
    private Material skyMat;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material.color = defaultColor;
        skyMat = new Material(RenderSettings.skybox); 
        RenderSettings.skybox = skyMat;
    }

    private void Update()
    {
        if (!isGazedAt) return;

        gazeDuration += Time.deltaTime;
        float gazeTimeToPressButton = SettingsManager.Instance.GazeToInteractDuration;

        meshRenderer.material.color = Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToPressButton);

        if (gazeDuration >= gazeTimeToPressButton)
        {
            PressButton();
            StartLaunch();
        }
    }

    private void PressButton()
    {
        if (!moving)
        {
            StartCoroutine(MoveSmooth());
            ResetGaze();
        }
    }

    public void OnPointerEnter()
    {
        isGazedAt = true;
    }

    public void OnPointerExit()
    {
        ResetGaze();
    }

    private void ResetGaze()
    {
        isGazedAt = false;
        gazeDuration = 0f;
        meshRenderer.material.color = defaultColor;
    }

    public void StartLaunch()
    {
        if (launched) return;
        launched = true;
        StartCoroutine(LaunchRoutine());
    }

    private IEnumerator MoveSmooth()
    {

        moving = true;
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = transform.localPosition + new Vector3(0, -moveDist, 0);

        float elapsedTime = 0;
        while (elapsedTime < bttnspeed)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / bttnspeed);

            transform.localPosition = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }
        transform.localPosition = endPos;
        yield return new WaitForSeconds(buttonPressedTime);
        startPos = transform.localPosition;
        endPos = transform.localPosition - new Vector3(0, -moveDist, 0);

        elapsedTime = 0;
        while (elapsedTime < bttnspeed)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / bttnspeed);

            transform.localPosition = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }
        transform.localPosition = endPos;

        moving = false;
    }

    private IEnumerator LaunchRoutine()
    {
        if (launchAudio != null) AudioManager.Instance.PlaySound(launchAudio);

        yield return new WaitForSeconds(delayBeforeLiftoff);


        Vector3 start = outside.position;
        Vector3 end = start + Vector3.down * dropDistance;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / launchDuration;
            float eased = t * t; 
            outside.position = Vector3.Lerp(start, end, eased);
            skyMat.SetFloat("_Pitch", Mathf.Lerp(0f, skyboxPitch, eased));

            yield return null;
        }

        if (missionCompletePanel != null) missionCompletePanel.SetActive(true);
    }
}
