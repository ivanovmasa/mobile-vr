using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class DoorController : MonoBehaviour
{

    [SerializeField] private float slideDistance = 4.5f;   
    [SerializeField] private float slideDuration = 4f;

    private bool isOpen = false;
    public void SlideUp() 
    {
        if (isOpen) return;      

        isOpen = true;
        StartCoroutine(Slide(Vector3.up * slideDistance));
    }

    private IEnumerator Slide(Vector3 offset)
    {
        Vector3 start = transform.position;
        Vector3 end = start + offset;

        float elapsed = 0f;
        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / slideDuration);
            transform.position = Vector3.Lerp(start, end, t);
            yield return null; 
        }

        transform.position = end;
    }
}
