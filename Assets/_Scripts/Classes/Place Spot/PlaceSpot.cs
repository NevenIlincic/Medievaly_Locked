using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceSpot : MonoBehaviour
{
    [SerializeField] private string requiredObjectTag = "Cube";
    private SpriteRenderer spriteRenderer;
    private string unfulfilledColor = "#FFFFFF";
    private string fulfilledColor = "#28EA00";

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetSpriteColor(unfulfilledColor);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredObjectTag))
        {
            SetSpriteColor(fulfilledColor);
            other.gameObject.layer = LayerMask.NameToLayer("Default");
            BoxCollider triggerZoneCollider = other.transform.GetChild(0).GetComponent<BoxCollider>();
 
            if (triggerZoneCollider != null)
            {
                triggerZoneCollider.enabled = false;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag(requiredObjectTag))
        {
            SetSpriteColor(unfulfilledColor);
        }
        
        
    }

    private void SetSpriteColor(string colorHex)
    {
        if (ColorUtility.TryParseHtmlString(colorHex, out Color parsedColor))
        {
            spriteRenderer.color = parsedColor;
        }
    }
}
