using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPickupHandler : MonoBehaviour
{
    public static PlayerPickupHandler Instance { get; private set; }

    [Tooltip("Empty child of the camera")]
    [SerializeField] private Transform holdPoint;

    [Header ("Nod to Drop Settings")]
    //[Tooltip("How far up (in degrees) the user must look for nod to count.")]
    //[SerializeField] private float minLookUpAngle = 25f;
    [Tooltip("Back within this many degrees of level counts as 'normal'.")]
    [SerializeField] private float normalAngle = 10f;
    [Tooltip("Max time between looking up and coming back to normal.")]
    [SerializeField] private float maxTime = 2f;

    private float headPitch;
    private bool lookedUp = false;
    private float gestureTimer;

    private Collider holdingObjectCollider;  
    private CollectableController holdingObject;
    private int heldOriginalLayer;

    private Camera mainCamera;

    private void Awake() => Instance = this;

    private void Start()
    {
        mainCamera = Camera.main;
        headPitch = GetHeadPitch();
    }

    private void Update()
    {
        if (holdingObject == null || Time.timeScale == 0f)
        {
            lookedUp = false;
            return;
        }

        if (DidLookUp()) 
            Drop();

    }

    public void PickUp(CollectableController item)
    {
        if (holdingObject != null) return;
        holdingObject = item;

        if (item.TryGetComponent(out Rigidbody rb)) rb.isKinematic = true;

        // No collisions with the player while carried.
        holdingObjectCollider = item.GetComponent<Collider>();
        if (holdingObjectCollider != null) holdingObjectCollider.enabled = false;

        heldOriginalLayer = item.gameObject.layer;
        item.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        item.transform.SetParent(holdPoint);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
        lookedUp = false;
    }

    public void Drop()
    {
        if (holdingObject == null) return;

        holdingObject.transform.SetParent(null);
        holdingObject.gameObject.layer = heldOriginalLayer;

        if (holdingObjectCollider != null) holdingObjectCollider.enabled = true;
        if (holdingObject.TryGetComponent(out Rigidbody rb)) rb.isKinematic = false;

        holdingObject = null;
        holdingObjectCollider = null;
    }

    public bool IsHolding => holdingObject != null;

    private float GetHeadPitch()
    {
        // Local Euler angles = “head tilt relative to the body” - Using eulerAngles in world space could break the angle detection if the parent rotates
        // Local angles stay correct even if the player body itself rotates.
        // localEulerAngles returns 0–360; DeltaAngle converts it to -180–180.
        return Mathf.DeltaAngle(0f, mainCamera.transform.localEulerAngles.x);
    }

    private bool DidLookUp()
    {
        float pitch = GetHeadPitch();

        if (pitch <= -SettingsManager.Instance.MinLookUpAngle)
        {
            if (!lookedUp)
            {
                lookedUp = true;
                gestureTimer = Time.time;
            }
        }
        else if (lookedUp && Mathf.Abs(pitch) <= normalAngle)
        {
            lookedUp = false;
            return Time.time - gestureTimer <= maxTime;
        }

        return false;
    }
}
