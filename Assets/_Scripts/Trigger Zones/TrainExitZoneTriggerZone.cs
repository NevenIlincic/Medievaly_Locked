using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainExitZoneTriggerZone : MonoBehaviour
{
    [SerializeField] private string requiredTrainTag = "Train";
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredTrainTag))
        {
            InteractiveSignals.TriggerOnTrainExitZoneEntered();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(requiredTrainTag))
        {
            InteractiveSignals.TriggerOnTrainExitZoneExited();
        }
    }
}
