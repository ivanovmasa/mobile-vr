using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    private float timeToInteract = 0.5f;
    private bool isGazedAt = false;
    private float gazeDuration = 0f;

    [SerializeField] private Color defaultColor = Color.gray;
    [SerializeField] private Color gazeColor = Color.yellow; 
    [SerializeField] private Color disabledColor = Color.cyan;
    [Tooltip("If true, the button will repeatedly trigger the onClick event while gazed at, at the rate of the repeat interval.")]
    [SerializeField] private bool isRepeated = false;
    [SerializeField] private float repeatInterval = 0.3f;
    [SerializeField] private AudioClip clickSoundEffect;

    private Image buttonImage;
    public bool isDisabled = false;
    public UnityEvent onClick;
    private bool hasActivated;
    private Collider gazeCollider;
    public string DebugState =>
    $"gazed: {isGazedAt}  disabled: {isDisabled}\ntime: {gazeDuration:F2}";

    void Awake()
    {
        buttonImage = gameObject.GetComponent<Image>();
        gazeCollider = GetComponent<Collider>();
    }


    void Update()
    {
        if (!isGazedAt || isDisabled)  return;

        gazeDuration += Time.unscaledDeltaTime;

        float timeNeeded = hasActivated ? repeatInterval : timeToInteract;

        if (!hasActivated)
            buttonImage.color = Color.Lerp(defaultColor, gazeColor, gazeDuration / timeToInteract);

        if (gazeDuration >= timeNeeded)
        {
            onClick?.Invoke();

            AudioManager.Instance.PlaySound(clickSoundEffect);

            if (isRepeated)
            {
                hasActivated = true;
                gazeDuration = 0f;  
            }
            else
            {
                ResetGaze();    
            }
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
    private void OnDisable()
    {
        ResetGaze();
    }


    private void ResetGaze()
    {
        isGazedAt = false;
        gazeDuration = 0f;
        hasActivated = false;
        buttonImage.color = isDisabled ? disabledColor : defaultColor;   
    }
    public void SetDisabled(bool disabled)
    {
        isDisabled = disabled;
        if (gazeCollider != null)
            gazeCollider.enabled = !disabled;   
        ResetGaze();                           
    }

}
