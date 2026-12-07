using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    [SerializeField] private Vector3 offset = new(-0.8f, 0.7f, 1.2f);
    [SerializeField] private bool followAlways = true;
    [SerializeField] private float deadZoneAngle = 45f;

    private Transform head;
    private float anchor;

    private void Awake()
    {
        head = Camera.main.transform;
    }

    private void OnEnable()
    {
        anchor = head.eulerAngles.y;
        PlaceAtAnchor();
    }

    private void LateUpdate()
    {
        if (!followAlways) return; 

        float headYaw = head.eulerAngles.y;
        if (Mathf.Abs(Mathf.DeltaAngle(anchor, headYaw)) > deadZoneAngle)
            anchor = headYaw;

        PlaceAtAnchor();
    }

    private void PlaceAtAnchor()
    {
        Quaternion yaw = Quaternion.Euler(0f, anchor, 0f);
        transform.position = head.position + yaw * offset;

        Vector3 toButton = transform.position - head.position;
        toButton.y = 0f;   
        transform.rotation = Quaternion.LookRotation(toButton);
    }
}
