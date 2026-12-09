using System;
using System.Collections;
using UnityEngine;

public class BoxController : MonoBehaviour
{

    //[SerializeField] private float gazeTimeToInteract = 2f;
    private bool isGazedAt = false;
    private float gazeDuration = 0f;

    private MeshRenderer meshRenderer;

    [Header("Box Colors")]
    [SerializeField] private Color defaultColor = Color.grey;
    [SerializeField] private Color gazeColor = Color.yellow;


    public enum Axis { X, Y, Z }

    [Header("Lid Animation Settings")]
    [SerializeField] private Transform lid;
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float lidMovementSpeed = 0.6f;
    [SerializeField] private Axis rotationAxis = Axis.X;

    [Header("Effects")]
    [SerializeField] private AudioClip[] openedSoundEffects;
    [SerializeField] private AudioClip[] closedSoundEffects;

    private Vector3 closedPosition;
    private Quaternion closedRotation;
    private float currentAngle = 0f;
    private bool isOpen = false;
    private bool moving = false;

    private void Awake()
    {
        closedPosition = lid.localPosition;
        closedRotation = lid.localRotation;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material.color = defaultColor;
    }

    void Update()
    {
        if (!isGazedAt || moving) return;

        gazeDuration += Time.deltaTime;
        float gazeTimeToInteract = SettingsManager.Instance.GazeToInteractDuration;

        meshRenderer.material.color = Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToInteract);
       
        if (gazeDuration >= gazeTimeToInteract)
        {
            isOpen = !isOpen;
            StartCoroutine(AnimateLid(isOpen ? openAngle : 0f));

            if (openedSoundEffects != null && openedSoundEffects.Length > 0 && isOpen)
                AudioManager.Instance.PlayRandomSpacialSound(openedSoundEffects, lid.position);
            else if (closedSoundEffects != null && closedSoundEffects.Length > 0 && !isOpen)
                AudioManager.Instance.PlayRandomSpacialSound(closedSoundEffects, lid.position);

            ResetGaze();
        }

    }

    private IEnumerator AnimateLid(float targetAngle)
    {
        moving = true;
        float startAngle = currentAngle;

        float elapsed = 0f;
        while (elapsed < lidMovementSpeed)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / lidMovementSpeed);
            SetLidAngle(Mathf.Lerp(startAngle, targetAngle, t));
            yield return null;
        }

        SetLidAngle(targetAngle);
        moving = false;
    }
    private void SetLidAngle(float angle)
    {
        lid.localPosition = closedPosition;
        lid.localRotation = closedRotation;

        Vector3 pivot = lid.TransformPoint(Vector3.zero);
        Vector3 axis = lid.TransformDirection(GetAxisVector());
        lid.RotateAround(pivot, axis, angle);

        currentAngle = angle;
    }

    private Vector3 GetAxisVector()
    {
        switch (rotationAxis)
        {
            case Axis.X:
                return Vector3.right;
            case Axis.Y:
                return Vector3.up;
            case Axis.Z:
                return Vector3.forward;
            default:
                return Vector3.right;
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
}
