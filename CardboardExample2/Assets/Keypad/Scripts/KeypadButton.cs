using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace NavKeypad
{
    public class KeypadButton : MonoBehaviour
    {
        [Header("Value")]
        [SerializeField] private string value;
        [Header("Button Animation Settings")]
        [SerializeField] private float bttnspeed = 0.1f;
        [SerializeField] private float moveDist = 0.0025f;
        [SerializeField] private float buttonPressedTime = 0.1f;
        [Header("Component References")]
        [SerializeField] private Keypad keypad;

        private bool moving;

       // [SerializeField] private float gazeTimeToPressButton = 2f;
        private bool isGazedAt = false;
        private float gazeDuration = 0f;
        private MeshRenderer meshRenderer;

        [Header("Button Colors")]
        [SerializeField] private Color defaultColor = Color.grey;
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

        public void PressButton()
        {
            if (!moving)
            {
                keypad.AddInput(value);
                StartCoroutine(MoveSmooth());
                ResetGaze();
            }
        }

        private IEnumerator MoveSmooth()
        {

            moving = true;
            Vector3 startPos = transform.localPosition;
            Vector3 endPos = transform.localPosition + new Vector3(0, 0, moveDist);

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
            endPos = transform.localPosition - new Vector3(0, 0, moveDist);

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
}