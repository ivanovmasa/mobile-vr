/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// A gaze-activated teleport point.
public class Teleporter : MonoBehaviour
{
    [Header("Teleporter Colors")]
    [SerializeField] private Color defaultColor = Color.yellow;
    [SerializeField] private Color gazeColor = Color.red;

    [Header("Effects")]
    [SerializeField] private AudioClip teleportationSoundEffect;

    [Header("Teleportation Settings")]
    [SerializeField] private GameObject player;
    [Tooltip("How long the user must look at the teleporter before being teleported.")]
    [SerializeField] private float gazeTimeToTeleport = 2f;
    
    private MeshRenderer meshRenderer;
    private bool isGazedAt = false;
    private float gazeDuration = 0f;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material.color = defaultColor;
    }

    // Start is called before the first frame update
    private void Start()
    {
          
    }

    // Update is called once per frame
    private void Update()
    {
        if (!isGazedAt) return;

        gazeDuration += Time.deltaTime;

        // Fade toward the gaze color so the user can see the teleport charging up.
        meshRenderer.material.color = Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToTeleport);

        if (gazeDuration >= gazeTimeToTeleport)
        {
            Teleport();
        }
    }

    // Called by CardboardReticlePointer when the reticle starts pointing at this object.
    public void OnPointerEnter()
    {
        isGazedAt = true;
        // Instant color change.
        // meshRenderer.material.color = gazeColor;
    }

    // Called by CardboardReticlePointer when the reticle stops pointing at this object.
    public void OnPointerExit()
    {
        ResetGaze();
    }

    private void Teleport()
    {
        AudioManager.Instance.PlaySound(teleportationSoundEffect);
        TeleportPlayerToPosition(transform.position);
        ResetGaze();
    }

    private void TeleportPlayerToPosition(Vector3 targetPosition)
    {
        // Move to the teleporter horizontally, but keep the player's current height.
        Vector3 teleportPosition = new Vector3(targetPosition.x, player.transform.position.y, targetPosition.z);
        player.transform.position = teleportPosition;
    }

    private void ResetGaze()
    {
        isGazedAt = false;
        gazeDuration = 0f;
        meshRenderer.material.color = defaultColor;
    }
}
