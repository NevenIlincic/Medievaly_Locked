using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTriggerZone : MonoBehaviour
{
    [SerializeField] private string ignoreRaycastLayer = "Ignore Raycast";
    [SerializeField] private string interactiveLayer = "Interactive";
    [SerializeField] private bool propagateToChildren = false;
    [SerializeField] private bool changeParentLayer = true;
    [SerializeField] private bool followParent = true;

    [SerializeField] private GameObject interactiveObject;
    [SerializeField] private GameObject triggerZonePivot;
 
    //private void Awake()
    //{
    //    parentObject = transform.parent.gameObject;
    //}

    private void LateUpdate()
    {
        if (followParent)
        {
            if (triggerZonePivot != null)
            {
                gameObject.transform.position = triggerZonePivot.transform.position;
            }
            else
            {
                gameObject.transform.position = interactiveObject.gameObject.transform.position;
            }
        }
    }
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
