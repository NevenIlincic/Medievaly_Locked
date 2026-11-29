using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CodePanelButton : Interactable
{
    [SerializeField] private int digit;

    private SpriteRenderer spriteRenderer;

    //Scripts
    [SerializeField] private ExitCodeController exitCodeController;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>();
      
    }
    protected override void Start()
    {
        if (digit == -1 || digit == 10)
        {
            spriteRenderer.enabled = false;
        }
        else
        {
            spriteRenderer.sprite = exitCodeController.GetDigitSpriteOfValue(digit);
        }
    }

    protected override void BeforeInteract()
    {

    }
    protected override void Interact()
    {
        InteractiveSignals.TriggerOnPanelCodeButtonPressed(digit);
        AudioManager.Instance.PlayHudInteractSound();
    }
}
