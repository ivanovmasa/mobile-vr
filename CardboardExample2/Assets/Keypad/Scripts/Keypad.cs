using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;

namespace NavKeypad
{
    public class Keypad : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onAccessGranted;
        [SerializeField] private UnityEvent onAccessDenied;
        //[Header("Combination Code (9 Numbers Max)")]
        //[SerializeField] private int keypadCombo = 12345;

        [Header("Random Code")]
        [SerializeField] private bool randomizeCode = true;
        [Tooltip("Cells in code order: first digit, second digit...")]
        [SerializeField] private CellDigit[] cells;

        public UnityEvent OnAccessGranted => onAccessGranted;
        public UnityEvent OnAccessDenied => onAccessDenied;

        [Header("Settings")]
        [SerializeField] private string accessGrantedText = "Granted";
        [SerializeField] private string accessDeniedText = "Denied";
        [SerializeField] private string itemsNotInsideText = "Items Not Inside";
        [SerializeField] private Collider boxInsideCollider;
        [SerializeField] private int numberOfItemsRequiredInside = 4;

        [Header("Visuals")]
        [SerializeField] private float displayResultTime = 1f;
        [Range(0, 5)]
        [SerializeField] private float screenIntensity = 2.5f;
        [Header("Colors")]
        [SerializeField] private Color screenNormalColor = new Color(0.98f, 0.50f, 0.032f, 1f); //orangy
        [SerializeField] private Color screenDeniedColor = new Color(1f, 0f, 0f, 1f); //red
        [SerializeField] private Color screenGrantedColor = new Color(0f, 0.62f, 0.07f); //greenish
        [SerializeField] private Color screenErrorColor = new Color(0f, 0.75f, 1f); //cyanish
        [Header("SoundFx")]
        [SerializeField] private AudioClip buttonClickedSfx;
        [SerializeField] private AudioClip accessDeniedSfx;
        [SerializeField] private AudioClip accessGrantedSfx;
        [Header("Component References")]
        [SerializeField] private Renderer panelMesh;
        [SerializeField] private TMP_Text keypadDisplayText;

        [Header("Box Counter")]
        [SerializeField] private TMP_Text boxCounterText;
        [SerializeField] private float counterRefreshInterval = 0.2f;
        [SerializeField] private Color counterIncompleteColor = Color.white;
        [SerializeField] private Color counterCompleteColor = new Color(0f, 0.62f, 0.07f);

        private int lastItemCount = -1;

        private string currentInput;
        private bool displayingResult = false;
        private bool accessWasGranted = false;
        private bool areItemsInside = false;
        private readonly HashSet<GameObject> countedItems = new HashSet<GameObject>();
        private readonly Collider[] overlapResults = new Collider[32];

        private int keypadCombo = 12345; // Default code, will be randomized if randomizeCode is true

        private void Awake()
        {
            if (randomizeCode && cells.Length > 0)
            {
                int code = 0;
                for (int i = 0; i < cells.Length; i++)
                {
                    // first digit 1-9 so the code never starts with 0
                    int digit = i == 0 ? UnityEngine.Random.Range(1, 10) : UnityEngine.Random.Range(0, 10);
                    cells[i].SetDigit(digit);
                    code = code * 10 + digit;
                }
                keypadCombo = code;
            }

            ClearInput();
            panelMesh.material.SetVector("_EmissionColor", screenNormalColor * screenIntensity);
        }

        private void OnEnable()
        {
            lastItemCount = -1;
            StartCoroutine(UpdateBoxCounterRoutine());
        }

        private IEnumerator UpdateBoxCounterRoutine()
        {
            var wait = new WaitForSeconds(counterRefreshInterval);
            while (true)
            {
                UpdateBoxCounter();
                yield return wait;
            }
        }

        private void UpdateBoxCounter()
        {
            if (boxCounterText == null || boxInsideCollider == null) return;

            int count = CountItemsInsideBox();
            if (count == lastItemCount) return;
            lastItemCount = count;

            bool complete = count >= numberOfItemsRequiredInside;
            boxCounterText.text = $"{Mathf.Min(count, numberOfItemsRequiredInside)}/{numberOfItemsRequiredInside}";
            boxCounterText.color = complete ? counterCompleteColor : counterIncompleteColor;
        }


        //Gets value from pressedbutton
        public void AddInput(string input)
        {
            AudioManager.Instance.PlaySound(buttonClickedSfx);
            if (displayingResult || accessWasGranted) return;
            switch (input)
            {
                case "enter":
                    CheckCombo();
                    break;
                default:
                    if (currentInput != null && currentInput.Length == 9) // 9 max passcode size 
                    {
                        return;
                    }
                    currentInput += input;
                    keypadDisplayText.text = currentInput;
                    break;
            }

        }
        public void CheckCombo()
        {
            if (int.TryParse(currentInput, out var currentKombo))
            {
                if (boxInsideCollider == null) 
                {
                    Debug.LogWarning("Box Inside Collider is not assigned in the inspector.");
                    return;
                }

                areItemsInside = CountItemsInsideBox() == numberOfItemsRequiredInside;

                bool granted = currentKombo == keypadCombo && areItemsInside;
                if (!displayingResult)
                {
                    StartCoroutine(DisplayResultRoutine(granted));
                }
            }
            else
            {
                Debug.LogWarning("Couldn't process input for some reason..");
            }

        }

        //mainly for animations 
        private IEnumerator DisplayResultRoutine(bool granted)
        {
            displayingResult = true;

            if (granted) AccessGranted();
            else if (!areItemsInside)
                ItemsNotInside();
            else
                AccessDenied();

            yield return new WaitForSeconds(displayResultTime);
            displayingResult = false;
            if (granted) yield break;
            ClearInput();
            panelMesh.material.SetVector("_EmissionColor", screenNormalColor * screenIntensity);

        }
        
        private int CountItemsInsideBox()
        {
            var box = (BoxCollider)boxInsideCollider;
            Transform t = box.transform;

            Vector3 center = t.TransformPoint(box.center);
            Vector3 halfExtents = Vector3.Scale(box.size, t.lossyScale) * 0.5f;

            int hitCount = Physics.OverlapBoxNonAlloc(center, halfExtents, overlapResults, t.rotation,
               ~0, QueryTriggerInteraction.Collide);

            countedItems.Clear();
            for (int i = 0; i < hitCount; i++)
            {
                Collider col = overlapResults[i];
                if (!col.CompareTag("Collectable")) continue;

                Vector3 itemCenter = col.bounds.center;
                if (box.ClosestPoint(itemCenter) != itemCenter) continue;

                countedItems.Add(col.gameObject);
            }
            return countedItems.Count;
        }

        private void AccessDenied()
        {
            keypadDisplayText.text = accessDeniedText;
            onAccessDenied?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenDeniedColor * screenIntensity);
            AudioManager.Instance.PlaySound(accessDeniedSfx);
        }

        private void ItemsNotInside()
        {
            keypadDisplayText.text = itemsNotInsideText;
            onAccessDenied?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenErrorColor * screenIntensity);
            AudioManager.Instance.PlaySound(accessDeniedSfx);
        }

        private void ClearInput()
        {
            currentInput = "";
            keypadDisplayText.text = currentInput;
        }

        private void AccessGranted()
        {
            accessWasGranted = true;
            keypadDisplayText.text = accessGrantedText;
            onAccessGranted?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenGrantedColor * screenIntensity);
            AudioManager.Instance.PlaySound(accessGrantedSfx);
        }

    }
}