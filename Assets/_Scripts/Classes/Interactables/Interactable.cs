using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] private GameObject buttonIconObject;
    private Renderer buttonIconRenderer;
    private MeshCollider collider;

    private bool isGazedAt = false;
    protected float gazeDuration = 0f;
    [SerializeField] protected float scaleMultiplier = 1.05f;
    [SerializeField] private bool isHudPart = true;

    protected bool isPickable = false;
    protected bool isVisible = true;
    protected Vector3 initialScale;
    protected Vector3 initialPosition;
    //Scripts
    [SerializeField] private SettingsController settingsController;

    protected virtual void Awake()
    {
        initialScale = transform.localScale;
        initialPosition = transform.position;

        if (buttonIconObject == null) { return; }
        collider = GetComponent<MeshCollider>();
        buttonIconRenderer = buttonIconObject.GetComponent<Renderer>();

    }

    protected virtual void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!isGazedAt) return;
        gazeDuration += Time.deltaTime;
        float gazeLimitToInteract = settingsController.GetGazeTimeLimitValue();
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
            BeforeInteract();
            Interact();
        }
    }

    protected virtual void BeforeInteract()
    {
        OnPointerExit();
    }

    protected virtual void OnEnable()
    {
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
        gazeDuration = 0f;

        if (!isPickable)
        {
            transform.localScale = initialScale;
        }
    }

    protected abstract void Interact();

    protected void CheckShouldRender()
    {
        if (buttonIconObject == null) { return; }
        if (!isVisible)
        {
            collider.enabled = false;
            buttonIconRenderer.enabled = false;
        }
        else
        {
            collider.enabled = true;
            buttonIconRenderer.enabled = true;
        }
    }
}
