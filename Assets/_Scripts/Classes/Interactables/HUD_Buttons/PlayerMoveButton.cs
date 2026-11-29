using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveButton : Interactable
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject floorControllerObject;

    private Player playerScript;
    private FloorController floorController;

    

    protected override void OnEnable()
    {
        base.OnEnable();
        //InteractiveSignals.OnObjectPickedUp += DeactivateButton;
        //InteractiveSignals.OnObjectPutDown += ActivateButton;

        //InteractiveSignals.OnPlayerWalkModeActivated += DeactivateButton;
        //InteractiveSignals.OnPlayerWalkModeDeactivated += ActivateButton;

        CheckShouldRender();
    }

    private void OnDestroy()
    {
        InteractiveSignals.OnPlayerPuttingDownModeActivated -= DeactivateButton;
        InteractiveSignals.OnPlayerPuttingDownModeDeactivated -= ActivateButton;
        InteractiveSignals.OnObjectPutDown -= ActivateButton;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
    }

    protected override void Awake()
    {
        base.Awake();
        InteractiveSignals.OnPlayerPuttingDownModeActivated += DeactivateButton;
        InteractiveSignals.OnPlayerPuttingDownModeDeactivated += ActivateButton;
        InteractiveSignals.OnObjectPutDown += ActivateButton;
    }

    protected override void Start()
    {
        base.Start();
        playerScript = player.GetComponent<Player>();
        floorController = floorControllerObject.GetComponent<FloorController>();
    }

    protected override void Interact()
    {
        if (playerScript == null) { return; }
        AudioManager.Instance.PlayHudInteractSound();
        if (playerScript.isWalkModeActivated)
        {
            DeactivateWalkMode();
            SetNotActiveMaterial();
        }
        else
        {
            ActivateWalkMode();
            SetActiveMaterial();
        }
    }

    private void DeactivateWalkMode()
    {
        floorController.ChangeToFloorLayerMask();
        playerScript.DeactivateWalkMode();
        InteractiveSignals.TriggerOnPLayerWalkModeDeactivated();
    }
    private void ActivateWalkMode()
    {
        floorController.ChangeToInteractiveLayerMask();
        playerScript.ActivateWalkMode();
        InteractiveSignals.TriggerOnPlayerWalkModeActivated();
    }

    private void ActivateButton()
    {
        isVisible = true;
        CheckShouldRender();
        //Interactable.EnableInteractable(gameObject);
    }

    private void DeactivateButton()
    {
        isVisible = false;
        playerScript.DeactivateWalkMode();
        CheckShouldRender();
        //Interactable.DisableInteractable(gameObject);
    }
}
