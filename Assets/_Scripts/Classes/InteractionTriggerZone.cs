using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTriggerZone : MonoBehaviour
{
    [SerializeField] private string ignoreRaycastLayer = "Ignore Raycast";
    [SerializeField] private string interactiveLayer = "Interactive";
    private GameObject parentObject;

    private void Awake()
    {
        parentObject = transform.parent.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        parentObject.layer = LayerMask.NameToLayer(interactiveLayer);
    }

    private void OnTriggerExit(Collider other)
    {
        parentObject.layer = LayerMask.NameToLayer(ignoreRaycastLayer);
    }
}
