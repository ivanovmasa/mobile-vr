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
    private Renderer[] renderers;
    Material glowing;
    Color emissionColor;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
            if(r.name == "Inner") { 
                glowing = r.material;
                emissionColor = glowing.GetColor("_EmissionColor");
            }
        
        SetColor(defaultColor);
    }

    private void Update()
    {
        if (!isGazedAt) return;

        gazeDuration += Time.deltaTime;
        SetColor(Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToInteract));

        //glowing.EnableKeyword("_EMISSION");
        //glowing.SetColor("_EmissionColor", Color.Lerp(emissionColor, gazeColor, gazeDuration / gazeTimeToInteract));

        if (gazeDuration >= gazeTimeToInteract)
        {
            Debug.Log("Gaze duration reached. Triggering interaction.");
            ResetGaze();
        }
    }

    public void OnPointerEnter()
    {
        isGazedAt = true;
    }

    public void OnPointerExit()
    {
        ResetGaze();
    }

    private void ResetGaze()
    {
        isGazedAt = false;
        gazeDuration = 0f;
        SetColor(defaultColor);
        //glowing.EnableKeyword("_EMISSION");
        //glowing.SetColor("_EmissionColor", emissionColor);
    }

    private void SetColor(Color c)
    {
        foreach (var r in renderers)
            r.material.color = c;
    }
}