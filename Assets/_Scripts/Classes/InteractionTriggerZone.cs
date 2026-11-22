using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTriggerZone : MonoBehaviour
{
    [SerializeField] private string ignoreRaycastLayer = "Ignore Raycast";
    [SerializeField] private string interactiveLayer = "Interactive";
    [SerializeField] private bool propagateToChildren = false;
    [SerializeField] private bool changeParentLayer = true;

    private GameObject parentObject;

    private void Awake()
    {
        parentObject = transform.parent.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (changeParentLayer)
            {
                parentObject.layer = LayerMask.NameToLayer(interactiveLayer);
                Debug.Log(parentObject);
            }
            if (propagateToChildren)
            {
                ChangeLayerInChildren(parentObject, interactiveLayer);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (changeParentLayer)
            {
                parentObject.layer = LayerMask.NameToLayer(ignoreRaycastLayer);
            }
            if (propagateToChildren)
            {
                ChangeLayerInChildren(parentObject, ignoreRaycastLayer);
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
