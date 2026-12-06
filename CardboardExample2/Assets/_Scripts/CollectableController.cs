using UnityEditor.Rendering;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CollectableController : MonoBehaviour
{

    [SerializeField] private float gazeTimeToInteract = 0.5f;
    private bool isGazedAt = false;
    private float gazeDuration = 0f;

    private MeshRenderer meshRenderer;

    [Header("Collectable Colors")]
    [SerializeField] private Color defaultColor = Color.grey;
    [SerializeField] private Color gazeColor = Color.yellow;
    private Renderer[] renderers;


    [Header("Effects")]
    [SerializeField] private AudioClip[] droppedSoundEffects;
    [Tooltip("How long the sound is muted when the scene first loads.")]
    [SerializeField] private float muteDuration = 0.5f;

    [Header("Glow")]
    [SerializeField] private Renderer glowingRenderer;

    Material glowing;
    Color emissionColor;

    public bool IsHeld { get; private set; }

    private Rigidbody rb;
    private Collider[] colliders;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();

        if (glowingRenderer != null)
        {
            glowing = glowingRenderer.material;
            emissionColor = glowing.GetColor("_EmissionColor");
        }

        SetColor(defaultColor);
    }

    private void Update()
    {
        if (!isGazedAt) return;

        gazeDuration += Time.deltaTime;
        SetColor(Color.Lerp(defaultColor, gazeColor, gazeDuration / gazeTimeToInteract));

        if (glowing != null)
        {
            glowing.EnableKeyword("_EMISSION");
            glowing.SetColor("_EmissionColor", Color.Lerp(emissionColor, gazeColor, gazeDuration / gazeTimeToInteract));
        }

        if (gazeDuration >= gazeTimeToInteract)
        {
            PlayerPickupHandler.Instance.PickUp(this);
            ResetGaze();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision == null || Time.timeSinceLevelLoad < muteDuration) return;
        
        if (droppedSoundEffects != null && droppedSoundEffects.Length > 0)
            AudioManager.Instance.PlayRandomSound(droppedSoundEffects);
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
        glowing.EnableKeyword("_EMISSION");
        glowing.SetColor("_EmissionColor", emissionColor);
    }

    private void SetColor(Color c)
    {
        foreach (var r in renderers)
            r.material.color = c;
    }
}