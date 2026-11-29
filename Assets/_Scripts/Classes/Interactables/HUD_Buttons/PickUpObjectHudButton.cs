using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpObjectHudButton : Interactable
{
    [SerializeField] private GameObject player;
    private bool isObjectPickedUp = false;

    private Player playerInfoScript;

    protected override void OnEnable()
    {
        base.OnEnable();
        //InteractiveSignals.OnObjectPickedUp += DeactivateButton;
        //InteractiveSignals.OnObjectPutDown += ActivateButton;

        ////InteractiveSignals.OnPlayerWalkModeActivated += DeactivateButton;
        ////InteractiveSignals.OnPlayerWalkModeDeactivated += ActivateButton;

        //InteractiveSignals.OnPlayerPuttingDownModeActivated += DeactivateButton;
        //InteractiveSignals.OnPlayerPuttingDownModeDeactivated += ActivateButton;

        CheckShouldRender();
    }

    protected override void Awake()
    {
        base.Awake();
        InteractiveSignals.OnObjectPickedUp += OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;

        //InteractiveSignals.OnPlayerWalkModeActivated += DeactivateButton;
        //InteractiveSignals.OnPlayerWalkModeDeactivated += ActivateButton;

        //InteractiveSignals.OnPlayerPuttingDownModeActivated += DeactivateButton;
        //InteractiveSignals.OnPlayerPuttingDownModeDeactivated += ActivateButton;
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnObjectPickedUp -= OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;

        //InteractiveSignals.OnPlayerWalkModeActivated += DeactivateButton;
        //InteractiveSignals.OnPlayerWalkModeDeactivated += ActivateButton;

        //InteractiveSignals.OnPlayerPuttingDownModeActivated -= DeactivateButton;
        //InteractiveSignals.OnPlayerPuttingDownModeDeactivated -= ActivateButton;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        //InteractiveSignals.OnObjectPickedUp -= DeactivateButton;
        //InteractiveSignals.OnObjectPutDown -= ActivateButton;

        //InteractiveSignals.OnPlayerWalkModeActivated -= DeactivateButton;
        //InteractiveSignals.OnPlayerWalkModeDeactivated -= ActivateButton;

        //InteractiveSignals.OnPlayerPuttingDownModeActivated -= DeactivateButton;
        //InteractiveSignals.OnPlayerPuttingDownModeDeactivated -= ActivateButton;
    }

    protected override void Start()
    {
        base.Start();
        playerInfoScript = player.GetComponent<Player>();
    }

    protected override void Interact()
    {
        if (playerInfoScript == null) { return; }

        AudioManager.Instance.PlayHudInteractSound();
        if (!playerInfoScript.isCarryingModeActivated)
        {
            ActivateCarryingMode();
            SetActiveMaterial();
        }
        else
        {
            DeactivateCarryingMode();
            SetNotActiveMaterial();
        }

    
    }
    private void ActivateCarryingMode()
    {
        playerInfoScript.ActivateCarryingMode();
        InteractiveSignals.TriggerOnPlayerCarryingModeActivated();
    }
    private void DeactivateCarryingMode()
    {
        playerInfoScript.DeactivateCarryingMode();
        InteractiveSignals.TriggerOnPlayerCarryingModeDeactivated();
    }
 
    private void OnObjectPickedUp(GameObject pickedObject)
    {
        isVisible = false;
        playerInfoScript.DeactivateCarryingMode();
        CheckShouldRender();
    }
    private void OnObjectPutDown()
    {
        isVisible = true;
        CheckShouldRender();
    }
}
