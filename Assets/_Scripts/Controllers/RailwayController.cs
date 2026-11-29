using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Splines;

enum TrainMoveDirection
{
    Forward,
    Backward
}
public class RailwayController : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject trainEnterButton;
    [SerializeField] private GameObject trainPlaceholder;
    [SerializeField] private GameObject hudControllerObject;
    [SerializeField] private GameObject playerPositionObjectAfterExit;
    [SerializeField] private Camera mainCamera;
    //[SerializeField] private GameObject[] trainButtons;
    [Header("Train interactables")]
    [SerializeField] private GameObject trainExitButton;
    [SerializeField] private TrainStartStopSwitch trainStartStopSwitchScript;
    [SerializeField] private TrainBackAndForthMovementSwitch trainBackAndForthMovementSwitch;
    //Scripts
    private Player playerInfoScript;
    private RailwayButton trainEnterButtonScript;
    private HUDButtonsController hudButtonsController;
    private SplineAnimate splineAnimate;

    private bool isPlayerOnTrain = false;
    private bool isInExitTrainZone = true;
    private bool isTrainStopped = true;
    private TrainMoveDirection trainMoveDirection = TrainMoveDirection.Forward;


    private void Update()
    {
        HandleTrainMovement();
       
    }

    private void LateUpdate()
    {
        if (!isPlayerOnTrain) { return; }

        player.transform.position = trainPlaceholder.transform.position;
        Quaternion currentEuler = trainPlaceholder.transform.rotation;
        currentEuler.z = 0f;
        player.transform.rotation = currentEuler;
        trainPlaceholder.transform.rotation = currentEuler;
        
    }

    private void Start()
    {
        InteractiveSignals.OnRailwayButtonPressed += MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart += StartTrain;
        InteractiveSignals.OnTrainStop += StopTrain;
        InteractiveSignals.OnTrainExit += ExitTrain;
        InteractiveSignals.OnTrainExitZoneEntered += OnTrainExitZoneEntered;
        InteractiveSignals.OnTrainExitZoneExited += OnTrainExitZoneExited;
        trainBackAndForthMovementSwitch.OnSwitchChanged += OnMovementSwitchChanged;

        playerInfoScript = player.GetComponent<Player>();
        splineAnimate = trainPlaceholder.GetComponent<SplineAnimate>();
        hudButtonsController = hudControllerObject.GetComponent<HUDButtonsController>();
        trainEnterButtonScript = trainEnterButton.GetComponent<RailwayButton>();
        //playerPositionObjectAfterExit = trainPlaceholder.transform.GetChild(0).gameObject;
        SetTrainExitButtonActive(false);
    }
 

    private void OnDestroy()
    {
        InteractiveSignals.OnRailwayButtonPressed -= MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart -= StartTrain;
        InteractiveSignals.OnTrainStop -= StopTrain;
        InteractiveSignals.OnTrainExit -= ExitTrain;
        InteractiveSignals.OnTrainExitZoneEntered -= OnTrainExitZoneEntered;
        InteractiveSignals.OnTrainExitZoneExited -= OnTrainExitZoneExited;
        trainBackAndForthMovementSwitch.OnSwitchChanged -= OnMovementSwitchChanged;
    }
    
    private void HandleTrainMovement()
    {
        if (isTrainStopped) { return; }

        float step = Time.deltaTime / splineAnimate.Duration;
        if (trainMoveDirection == TrainMoveDirection.Backward)
        {
            step = -step;
        }
        float splineElapsedTime = splineAnimate.NormalizedTime + step;
        splineElapsedTime = Mathf.Repeat(splineElapsedTime, 1f);

        splineAnimate.NormalizedTime = splineElapsedTime;
    }
    private void MovePlayerOnRailway()
    {
        if (isPlayerOnTrain) { return; }

        player.transform.position = trainPlaceholder.transform.position;

        hudButtonsController.DeactivateCurrentHudButtons();
        trainEnterButtonScript.SetCanPress(false);
        isPlayerOnTrain = true;
        Interactable.EnableInteractable(trainExitButton);
    }
    private void StartTrain()
    {
        SetTrainExitButtonActive(false);
        if (splineAnimate != null)
        {
            isTrainStopped = false;
        }
        AudioManager.Instance.PlayStopMinecartSound(true);
    }
    private void StopTrain()
    {
        if (splineAnimate != null)
        {
            isTrainStopped = true;
        }
        if (isInExitTrainZone)
        {
            SetTrainExitButtonActive(true);
        }
        else
        {
            SetTrainExitButtonActive(false);
        }
        AudioManager.Instance.PlayStopMinecartSound(false);
    }

    private void ExitTrain()
    {
        player.transform.rotation = Quaternion.identity;
        if (!isPlayerOnTrain) { return; }
        isPlayerOnTrain = false;
        StopTrain();
        StartCoroutine(ExitRoutine());

        //Camera rotation
        Quaternion cameraRotation = mainCamera.transform.rotation;
        cameraRotation.z = 0f;
        mainCamera.transform.rotation = cameraRotation;
    }

    private IEnumerator ExitRoutine()
    {

        yield return new WaitForEndOfFrame();
        player.transform.position = playerPositionObjectAfterExit.transform.position;

        hudButtonsController.ActivateCurrentHudButtons();
        trainStartStopSwitchScript.TurnOffManually();
        Interactable.DisableInteractable(trainExitButton);

        yield return new WaitForSeconds(0.5f);
        trainEnterButtonScript.SetCanPress(true);
    }

    private void SetTrainExitButtonActive(bool isActive)
    {
        trainExitButton.SetActive(isActive);
    }

    private void OnTrainExitZoneEntered()
    {
        isInExitTrainZone = true;
    }
    private void OnTrainExitZoneExited()
    {
        isInExitTrainZone = false;
    }

    private void OnMovementSwitchChanged(bool isForward)
    {
        if (splineAnimate != null)
        {
            if (isForward)
            {
                trainMoveDirection = TrainMoveDirection.Forward;
                trainBackAndForthMovementSwitch.TurnOnManually();
            }
            else
            {
                trainMoveDirection = TrainMoveDirection.Backward;
                trainBackAndForthMovementSwitch.TurnOffManually();
            }
        }
    }
}
