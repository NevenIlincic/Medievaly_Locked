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
    //[SerializeField] private GameObject[] trainButtons;

    //Scripts
    private Player playerInfoScript;
    private RailwayButton trainEnterButtonScript;
    private HUDButtonsController hudButtonsController;
    private SplineAnimate splineAnimate;

    private bool isPlayerOnTrain = false;
    private void Awake()
    {
        playerInfoScript = player.GetComponent<Player>();
        splineAnimate = trainPlaceholder.GetComponent<SplineAnimate>();
        hudButtonsController = hudControllerObject.GetComponent<HUDButtonsController>();
        trainEnterButtonScript = trainEnterButton.GetComponent<RailwayButton>();
        
    }

    private void LateUpdate()
    {
        if (!isPlayerOnTrain) { return; }
        player.transform.position = trainPlaceholder.transform.position; 
    }

    private void OnEnable()
    {
        InteractiveSignals.OnRailwayButtonPressed += MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart += StartTrain;
        InteractiveSignals.OnTrainStop += StopTrain;
        InteractiveSignals.OnTrainExit += ExitTrain;
    }

    private void OnDisable()
    {
        InteractiveSignals.OnRailwayButtonPressed -= MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart -= StartTrain;
        InteractiveSignals.OnTrainStop -= StopTrain;
        InteractiveSignals.OnTrainExit -= ExitTrain;
    }
    private void MovePlayerOnRailway()
    {
        trainEnterButtonScript.SetCanPress(false);
        playerInfoScript.SetTeleportationPoint(player.transform.position);
        //player.transform.position = trainPlaceholder.transform.position;
        isPlayerOnTrain = true;
        hudButtonsController.DeactivateCurrentHudButtons();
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
        StopTrain();
        isPlayerOnTrain = false;
        player.transform.position = playerInfoScript.teleportPoint;
        trainEnterButtonScript.SetCanPress(true);
        hudButtonsController.ActivateCurrentHudButtons();
        //Debug.Log("POSLE OVDE!");
       // Debug.Log($"POZICIJA IGRACA: {player.transform.position}");
    }
}
