using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextHudPageButton : Interactable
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
        HUDButtonsController.ChangeHudToNextPage();
        AudioManager.Instance.PlayHudInteractSound();
    }
}
