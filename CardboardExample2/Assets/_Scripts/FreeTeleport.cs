using UnityEngine;

public class FreeTeleport : MonoBehaviour
{
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private float timeToTeleport = 2f;
    [Tooltip("How far the players gaze can deviate from the target spot.")]
    [SerializeField] private float delta = 0.5f;
    [Tooltip("How long the gaze must stay on a spot before the indicator appears.")]
    [SerializeField] private float lockOnTime = 0.2f;
    [SerializeField] private GameObject teleportTargetIndicator;

    [SerializeField] private AudioClip teleportSoundEffect;

    private Camera cam;
    private Rigidbody rb;

    private Vector3 teleportTarget;
    private bool hasTarget = false;
    private bool indicatorShown = false;
    private float gazeDuration = 0f;

    private void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
        teleportTargetIndicator.SetActive(false);
    }

    void Update()
    {
        if (!TryGetTeleportTarget(out Vector3 point))
        {
            ResetGaze();
            return;
        }

        if (!hasTarget || Vector3.Distance(point, teleportTarget) > delta)
        {
            ResetGaze();
            hasTarget = true;
            teleportTarget = point;
            return;
        }

        gazeDuration += Time.deltaTime;

        if (!indicatorShown && gazeDuration >= lockOnTime)
        {
            indicatorShown = true;
            teleportTargetIndicator.transform.position = teleportTarget + Vector3.up * 0.01f;
            teleportTargetIndicator.SetActive(true);
        }

        if (gazeDuration >= timeToTeleport)
        {
            TeleportPlayerToPosition(teleportTarget);
            AudioManager.Instance.PlaySound(teleportSoundEffect);
            ResetGaze();
        }

    }

    private void ResetGaze()
    {
        hasTarget = false;
        indicatorShown = false;
        gazeDuration = 0f;
        teleportTargetIndicator.SetActive(false);
    }

    private bool TryGetTeleportTarget(out Vector3 target)
    {
        target = Vector3.zero;
        Ray gazeRay = new(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(gazeRay, out RaycastHit hit, maxDistance) ||
            !hit.collider.CompareTag("Floor"))
            return false;

        target = hit.point;
        return true;
    }

    private void TeleportPlayerToPosition(Vector3 targetPosition)
    {
        Vector3 teleportPosition = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        if (rb != null) rb.position = teleportPosition;
        else transform.position = teleportPosition;
    }

    private void OnDisable()
    {
        hasTarget = false;
        gazeDuration = 0f;
        teleportTarget = Vector3.zero;
    }
}
