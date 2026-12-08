using TMPro;
using UnityEngine;

public class GazeDebug : MonoBehaviour
{
    [SerializeField] private TMP_Text output;

    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 10f))
        {
            GameObject obj = hit.collider.gameObject;
            string text = $"{obj.name}\nlayer: {LayerMask.LayerToName(obj.layer)}\n{hit.distance:F2} m";

            ButtonController button = obj.GetComponent<ButtonController>();
            if (button != null)
                text += $"\n{button.DebugState}";

            output.text = text;
        }
        else
        {
            output.text = "nothing";
        }
    }
}