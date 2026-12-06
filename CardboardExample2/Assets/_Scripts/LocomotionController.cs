using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocomotionController : MonoBehaviour
{
    [SerializeField] private LookToWalk lookToWalk;
    [SerializeField] private FreeTeleport freeTeleport;

    private void Start()
    {
        Apply(SettingsManager.Instance.Locomotion);
        SettingsManager.Instance.LocomotionChanged += Apply;
    }

    private void OnDestroy()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.LocomotionChanged -= Apply;
    }

    private void Apply(LocomotionMode mode)
    {
        lookToWalk.enabled = mode == LocomotionMode.LookToWalk;
        freeTeleport.enabled = mode == LocomotionMode.FreeTeleport;
    }
}
