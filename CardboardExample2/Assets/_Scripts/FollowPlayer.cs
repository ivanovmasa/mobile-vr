using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    private Camera mainCamera;
    [SerializeField] private Vector3 offset = new(-0.8f, 0.7f, 1.2f);
    [SerializeField] private float deadZoneAngle = 45f;
    [SerializeField] private float followSpeed = 4f;   

    [Header("Walls")]
    [SerializeField] private LayerMask wallLayers = ~0;  
    [SerializeField] private float wallMargin = 0.05f;
    [SerializeField] private float minDistance = 0.4f;
    [SerializeField] private float checkRadius = 0.1f;

    private Transform head;
    private float anchor;         
    private float currentYaw;     
    private Vector3 normalScale;

    private void Awake()
    {
        head = Camera.main.transform;
        normalScale = transform.localScale;
    }

    private void OnEnable()
    {
        anchor = head.eulerAngles.y;
        currentYaw = anchor;      
        Place();
    }


    void LateUpdate()
    {
        float headYaw = head.eulerAngles.y;
        if (Mathf.Abs(Mathf.DeltaAngle(anchor, headYaw)) > deadZoneAngle)
            anchor = headYaw;

        currentYaw = Mathf.LerpAngle(currentYaw, anchor, followSpeed * Time.unscaledDeltaTime);

        Place();
    }

    private void Place()
    {
        Quaternion yaw = Quaternion.Euler(0f, currentYaw, 0f);
        Vector3 toTarget = yaw * offset;
        float fullDistance = toTarget.magnitude;
        Vector3 direction = toTarget / fullDistance;

        float distance = fullDistance;
        if (Physics.SphereCast(head.position, checkRadius, direction, out RaycastHit hit, fullDistance,
                        wallLayers, QueryTriggerInteraction.Ignore))
        {
            distance = Mathf.Max(hit.distance - wallMargin, minDistance);
        }

        transform.position = head.position + direction * distance;
        transform.localScale = normalScale * (distance / fullDistance);

        Vector3 toUI = transform.position - head.position;
        toUI.y = 0f;
        transform.rotation = Quaternion.LookRotation(toUI);
        Physics.SyncTransforms();
    }
}
