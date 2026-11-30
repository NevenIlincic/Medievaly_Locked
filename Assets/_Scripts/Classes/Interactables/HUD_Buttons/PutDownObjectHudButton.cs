using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GameObject))]
public class PutDownObjectHudButton : Interactable
{
    [SerializeField] private GameObject player;
   // [SerializeField] private GameObject floorControllerObject;

    private Player playerInfoScript;
  //  private FloorController floorController;
  

    private bool isObjectPickedUp = false;
    protected override void Interact()
    {
        if (playerInfoScript == null || !isObjectPickedUp) { return; }
        AudioManager.Instance.PlayHudInteractSound();
        if (playerInfoScript.isPuttingDownModeActivated)
        {
            DeactivatePuttingDownMode();
            SetNotActiveMaterial();
        }
        else
        {
            ActivatePuttingDownMode();
            SetActiveMaterial();
        }
    }

    private void ActivatePuttingDownMode()
    {
        floorController.ChangeToInteractiveLayerMask();
        playerInfoScript.ActivatePuttingDownMode();
        InteractiveSignals.TriggerOnPlayerPuttingDownModeActivated();
    }
    private void DeactivatePuttingDownMode()
    {
        floorController.ChangeToFloorLayerMask();
        playerInfoScript.DeactivatePuttingDownMode();
        InteractiveSignals.TriggerOnPLayerPuttingDownModeDeactivated();
    }

    protected override void Awake()
    {
        base.Awake();
        isVisible = false;
        InteractiveSignals.OnPlayerWalkModeActivated += DisableButton;
        InteractiveSignals.OnPlayerWalkModeDeactivated += EnableButton;
        InteractiveSignals.OnObjectPickedUp += OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
        InteractiveSignals.OnRailwayButtonPressed += DeselectButton;
        InteractiveSignals.OnTrainExit += EnableButton;

    }

    protected override void OnEnable()
    {
        base.OnEnable();
        //InteractiveSignals.OnObjectPickedUp += OnObjectPickedUp;
        //InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
        CheckShouldRender();

    }
    private void OnDestroy()
    {
        InteractiveSignals.OnPlayerWalkModeActivated -= DisableButton;
        InteractiveSignals.OnPlayerWalkModeDeactivated -= EnableButton;
        InteractiveSignals.OnObjectPickedUp -= OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;
        InteractiveSignals.OnRailwayButtonPressed -= DeselectButton;
        InteractiveSignals.OnTrainExit -= EnableButton;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        //InteractiveSignals.OnObjectPickedUp -= OnObjectPickedUp;
        //InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;

    }

    protected override void Start()
    {
        base.Start();
        playerInfoScript = player.GetComponent<Player>();
        //floorController = floorControllerObject.GetComponent<FloorController>();
    }
    
    private void OnObjectPickedUp(GameObject pickedObject)
    {
        isObjectPickedUp = true;
        isVisible = true;
        CheckShouldRender();
        EnableButton();
    }
    private void OnObjectPutDown()
    {
        isObjectPickedUp = false;
        isVisible = false;
        playerInfoScript.DeactivatePuttingDownMode();
        CheckShouldRender();
        DisableButton();
    }

    private void DeselectButton()
    {
        SetNotActiveMaterial();
    }

    private void EnableButton()
    {
        EnableInteractable(gameObject);
    }
    private void DisableButton()
    {
        DisableInteractable(gameObject);
    }
}
