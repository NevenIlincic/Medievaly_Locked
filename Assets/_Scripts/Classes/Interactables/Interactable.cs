using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Header("Selected/Not selected sprite icons")]
    [SerializeField] private Material selectedMaterial;
    [SerializeField] private Material notSelectedMaterial;

    [SerializeField] private GameObject buttonIconObject;
    protected Renderer buttonIconRenderer;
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
    [Header("Controllers")]
    [SerializeField] private SettingsController settingsController;
    [SerializeField] protected FloorController floorController;

    //MATERIAL INFO
    [Header("OUTLINE MATERIAL INFO")]
    [SerializeField] private bool hasShaderMaterial = false;
    [SerializeField] private float activeOutlineSize = 1.1f;
    [SerializeField] private float hiddenOutlineSize = 1.0f;
    [SerializeField] private string outlineSizeShaderProperty = "_Outline_Size";
    [SerializeField] private int shaderMaterialIndex = 1;
    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock materialPropertyBlock;
    private int outlineSizeId;

    [Header("IS NEEDED FOR TUTORIAL PROGRESS")]
    [SerializeField] protected bool isTutorial = false;

    [Header("IS BUTTON PAUSABLE")]
    [SerializeField] private bool isPausable = true;

    protected virtual void Awake()
    {
        initialScale = transform.localScale;
        initialPosition = transform.position;

        if (buttonIconObject != null) { 
            buttonIconRenderer = buttonIconObject.GetComponent<Renderer>();
        }
        collider = GetComponent<MeshCollider>();
        meshRenderer = GetComponent<MeshRenderer>();
        //Material info
        if (hasShaderMaterial)
        {

            materialPropertyBlock = new MaterialPropertyBlock();
            outlineSizeId = Shader.PropertyToID(outlineSizeShaderProperty);
       
            SetOutlineVisible(false);
        }
    }

    protected virtual void Start()
    {

    }

    protected void SetActiveMaterial()
    {
        if (buttonIconRenderer == null || selectedMaterial == null) { return; }
        buttonIconRenderer.sharedMaterial = selectedMaterial;
    }
    protected void SetNotActiveMaterial()
    {
        if (buttonIconRenderer == null || notSelectedMaterial == null) { return; }
        buttonIconRenderer.sharedMaterial = notSelectedMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGazedAt)
        {
            SetOutlineVisible(false);
            return;
        }
        SetOutlineVisible(true);

        if (isPausable) {
            gazeDuration += Time.deltaTime;
        }
        else
        {
            gazeDuration += Time.unscaledDeltaTime;
        }

            //gazeDuration += Time.unscaledDeltaTime;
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
        if (isHudPart)
        {
            AudioManager.Instance.PlayButtonHoverSound();
            if (floorController != null)
            {
                bool shouldRenderMarkers = false;
                floorController.ShouldRenderMarkers(shouldRenderMarkers);
            }
        }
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
        if (isHudPart && floorController != null)
        {
            bool shouldRenderMarkers = true;
            floorController.ShouldRenderMarkers(shouldRenderMarkers);
        }
    }

    protected abstract void Interact();

    protected void CheckShouldRender()
    {
        if (buttonIconObject == null) { return; }
        if (!isVisible)
        {
            collider.enabled = false;
            SetNotActiveMaterial();
            buttonIconRenderer.enabled = false;
        }
        else
        {
            collider.enabled = true;
            buttonIconRenderer.enabled = true;
        }
    }

    private void SetOutlineVisible(bool visible)
    {
        if (!hasShaderMaterial || meshRenderer == null) return;

        float outlineSize = 0f;
        if (visible && ShouldShowOutline())
        {
            outlineSize = activeOutlineSize;
        }
        else
        {
            outlineSize = hiddenOutlineSize;
        }
        meshRenderer.GetPropertyBlock(materialPropertyBlock, shaderMaterialIndex);
        materialPropertyBlock.SetFloat(outlineSizeId, outlineSize);
        meshRenderer.SetPropertyBlock(materialPropertyBlock, shaderMaterialIndex);
    }

    protected virtual bool ShouldShowOutline()
    {
        return true;
    }

}
