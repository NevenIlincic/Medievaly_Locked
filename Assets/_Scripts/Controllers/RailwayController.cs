using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Splines;

public class RailwayController : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject trainEnterButton;
    [SerializeField] private GameObject trainPlaceholder;
    [SerializeField] private GameObject hudControllerObject;
    [SerializeField] private GameObject trainExitButton;
    //[SerializeField] private GameObject[] trainButtons;

    private GameObject playerPositionObjectAfterExit;

    //Scripts
    private Player playerInfoScript;
    private RailwayButton trainEnterButtonScript;
    private HUDButtonsController hudButtonsController;
    private SplineAnimate splineAnimate;
    [SerializeField] private TrainStartStopSwitch trainStartStopSwitchScript;

    private bool isPlayerOnTrain = false;
    private bool isInExitTrainZone = true;
    //private void Start()
    //{
       
    //}
  
    private void LateUpdate()
    {
        if (!isPlayerOnTrain) { return; }
        player.transform.position = trainPlaceholder.transform.position; 
    }

    private void Start()
    {
        InteractiveSignals.OnRailwayButtonPressed += MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart += StartTrain;
        InteractiveSignals.OnTrainStop += StopTrain;
        InteractiveSignals.OnTrainExit += ExitTrain;
        InteractiveSignals.OnTrainExitZoneEntered += OnTrainExitZoneEntered;
        InteractiveSignals.OnTrainExitZoneExited += OnTrainExitZoneExited;

        playerInfoScript = player.GetComponent<Player>();
        splineAnimate = trainPlaceholder.GetComponent<SplineAnimate>();
        hudButtonsController = hudControllerObject.GetComponent<HUDButtonsController>();
        trainEnterButtonScript = trainEnterButton.GetComponent<RailwayButton>();
        playerPositionObjectAfterExit = trainPlaceholder.transform.GetChild(0).gameObject;
    }
 

    private void OnDestroy()
    {
        InteractiveSignals.OnRailwayButtonPressed -= MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart -= StartTrain;
        InteractiveSignals.OnTrainStop -= StopTrain;
        InteractiveSignals.OnTrainExit -= ExitTrain;
        InteractiveSignals.OnTrainExitZoneEntered -= OnTrainExitZoneEntered;
        InteractiveSignals.OnTrainExitZoneExited -= OnTrainExitZoneExited;
    }
    private void MovePlayerOnRailway()
    {
        //playerInfoScript.SetTeleportationPoint(player.transform.position);
        playerInfoScript.SetTeleportationPoint(playerPositionObjectAfterExit.transform.position);
        //player.transform.position = trainPlaceholder.transform.position;
        hudButtonsController.DeactivateCurrentHudButtons();
        trainEnterButtonScript.SetCanPress(false);
        isPlayerOnTrain = true;
        Interactable.EnableInteractable(trainExitButton);
        //Debug.Log($"PRE TELEPORTOVANJA: {playerInfoScript.teleportPoint}");
    }
    private void StartTrain()
    {
        if (splineAnimate != null)
        {
            splineAnimate.Play();
        }
    }
    private void StopTrain()
    {
        if (splineAnimate != null)
        {
            splineAnimate.Pause();
        }
    }

    private void ExitTrain()
    {
        isPlayerOnTrain = false;
        StopTrain();
        player.transform.position = playerPositionObjectAfterExit.transform.position;
        trainEnterButtonScript.SetCanPress(true);
        hudButtonsController.ActivateCurrentHudButtons();
        trainStartStopSwitchScript.TurnOffManually();
        Interactable.DisableInteractable(trainExitButton);
    }

    private void SetTrainExitButtonActive(bool isActive)
    {
        trainExitButton.SetActive(isActive);
    }

    private void OnTrainExitZoneEntered()
    {
        SetTrainExitButtonActive(true);
    }
    private void OnTrainExitZoneExited()
    {
        SetTrainExitButtonActive(false);
    }
}
