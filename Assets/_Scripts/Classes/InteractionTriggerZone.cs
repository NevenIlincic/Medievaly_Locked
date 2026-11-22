using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTriggerZone : MonoBehaviour
{
    [SerializeField] private string ignoreRaycastLayer = "Ignore Raycast";
    [SerializeField] private string interactiveLayer = "Interactive";
    [SerializeField] private bool propagateToChildren = false;
    [SerializeField] private bool changeParentLayer = true;

    [SerializeField] private GameObject interactiveObject;

    //private void Awake()
    //{
    //    parentObject = transform.parent.gameObject;
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (changeParentLayer)
            {
                interactiveObject.layer = LayerMask.NameToLayer(interactiveLayer);
            }
            if (propagateToChildren)
            {
                ChangeLayerInChildren(interactiveObject, interactiveLayer);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (changeParentLayer)
            {
                interactiveObject.layer = LayerMask.NameToLayer(ignoreRaycastLayer);
            }
            if (propagateToChildren)
            {
                ChangeLayerInChildren(interactiveObject, ignoreRaycastLayer);
            }
        }
    }

    private void ChangeLayerInChildren(GameObject parent, string layerName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>())
        {
            if (child.CompareTag("Trigger_Zone")) { continue; }
            child.gameObject.layer = LayerMask.NameToLayer(layerName);
        }
    }
}
