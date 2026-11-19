using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceSpot : MonoBehaviour
{
    [SerializeField] private string requiredObjectTag = "Cube";
    [SerializeField] private int codeNumberIndex = 2;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer codeSpriteRenderer;
    private string unfulfilledColor = "#FFFFFF";
    private string fulfilledColor = "#28EA00";

    private bool isActivated = false;

    //Scripts
    [Header("Scripts")]
    [SerializeField] private ExitCodeController exitCodeController;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetSpriteColor(unfulfilledColor);

        //Digit Sprite
        codeSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        codeSpriteRenderer.enabled = false;
        codeSpriteRenderer.sprite = exitCodeController.GetDigitSprite(codeNumberIndex);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredObjectTag) && !isActivated)
        {
            isActivated = true;
            SetSpriteColor(fulfilledColor);
            other.gameObject.layer = LayerMask.NameToLayer("Default");
            BoxCollider triggerZoneCollider = other.transform.GetChild(0).GetComponent<BoxCollider>();
 
            if (triggerZoneCollider != null)
            {
                triggerZoneCollider.enabled = false;
            }

            codeSpriteRenderer.enabled = true;
            InteractiveSignals.TriggerOnPickablePutOnRightSpot();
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
