using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviousHudPageButton : Interactable
{
    [SerializeField] private GameObject HudButtonsObject;

    private HUDButtonsController HUDButtonsController;

    protected override void Awake()
    {
        base.Awake();
        HUDButtonsController = HudButtonsObject.GetComponent<HUDButtonsController>();
    }
    protected override void Interact()
    {
        HUDButtonsController.ChangeHudToPreviousPage();
        AudioManager.Instance.PlayHudInteractSound();
    }
}

