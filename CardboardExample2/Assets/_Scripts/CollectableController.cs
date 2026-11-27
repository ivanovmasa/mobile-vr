using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{

    [SerializeField] private float gazeTimeToInteract = 2f;
    private bool isGazedAt = false;
    private float gazeDuration = 0f;

    private MeshRenderer meshRenderer;

    [Header("Collectable Colors")]
    [SerializeField] private Color defaultColor = Color.grey;
    [SerializeField] private Color gazeColor = Color.yellow;
    // Start is called before the first frame update
    private Renderer[] renderers;

    private void Awake()
    {
        // The visible mesh may be on child objects, so grab all of them.
        renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            Debug.LogError($"{name}: no Renderer found on this object or its children.", this);

        SetColor(defaultColor);
    }

    private void Update()
    {
        if (!isGazedAt) return;

        gazeDuration += Time.deltaTime;
        SetColor(Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToInteract));

        if (gazeDuration >= gazeTimeToInteract)
        {
            Debug.Log("Gaze duration reached. Triggering interaction.");
            ResetGaze();
        }
    }

    // Called by CardboardReticlePointer.
    public void OnPointerEnter() => isGazedAt = true;

    // Called by CardboardReticlePointer.
    public void OnPointerExit() => ResetGaze();

    private void ResetGaze()
    {
        isGazedAt = false;
        gazeDuration = 0f;
        SetColor(defaultColor);
    }

    private void SetColor(Color c)
    {
        foreach (var r in renderers)
            r.material.color = c;
    }
}