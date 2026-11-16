using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{

    private bool isGazedAt = false;
    protected float gazeDuration = 0f;
    [SerializeField] private float gazeLimitToInteract = 2.0f;
    [SerializeField] private float scaleMultiplier = 1.05f;
    [SerializeField] private bool isHudPart = true;
    private Vector3 initialScale;
 

    protected void Awake()
    {
        initialScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGazedAt) return;
        gazeDuration += Time.deltaTime;

        //Skaliranje samo HUD dugmadi
        if (isHudPart)
        {
            float progress = Mathf.Clamp01(gazeDuration / gazeLimitToInteract);
            Vector3 targetScale = initialScale * scaleMultiplier;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, progress);
        }

        if (gazeDuration >= gazeLimitToInteract)
        {
            gazeDuration = 0f;
            Interact();
        }
    }

    protected virtual void OnDisable()
    {
        OnPointerExit();
    }

    public void OnPointerEnter()
    {
        isGazedAt = true;
    }

    public static void DisableInteractable(GameObject interactable)
    {
        interactable.layer = LayerMask.NameToLayer("Ignore Raycast");
        interactable.SetActive(false);
    }
    public static void EnableInteractable(GameObject interactable)
    {
        interactable.layer = LayerMask.NameToLayer("Interactive");
        interactable.SetActive(true);
    }
    public void OnPointerExit()
    {
        isGazedAt = false;
        transform.localScale = initialScale;
        gazeDuration = 0f;
    }

    protected abstract void Interact();
}
