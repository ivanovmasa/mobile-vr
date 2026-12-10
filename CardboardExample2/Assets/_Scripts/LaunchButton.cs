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
    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material.color = defaultColor;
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

    // Update is called once per frame
    public void OnPointerEnter()
    {
        isGazedAt = true;
        // Instant color change.
        // meshRenderer.material.color = gazeColor;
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
}
