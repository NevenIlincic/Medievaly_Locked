using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class InteractiveSignals
{
    ///Railway Signals
    public static event Action OnRailwayButtonPressed;
    public static event Action OnTrainStart;
    public static event Action OnTrainStop;
    public static event Action OnTrainExit;

    public static void TriggerOnRailwayButtonPressed() => OnRailwayButtonPressed?.Invoke();
    public static void TriggerOnTrainStart() => OnTrainStart?.Invoke();
    public static void TriggerOnTrainStop() => OnTrainStop?.Invoke();
    public static void TriggerOnTrainExit() => OnTrainExit?.Invoke();

    ///Light Switch Signals
    public static event Action OnLightTurnedOn;
    public static event Action OnLightTurnedOff;

    public static void TriggerOnLightTurnedOn() => OnLightTurnedOn?.Invoke();
    public static void TriggerOnLightTurnedOff() => OnLightTurnedOff?.Invoke();


    ///////Pickable objects
    //Carrying Mode
    public static event Action OnPlayerCarryingModeActivated;
    public static event Action OnPlayerCarryingModeDeactivated;
    //Putting down mode
    public static event Action OnPlayerPuttingDownModeActivated;
    public static event Action OnPlayerPuttingDownModeDeactivated;
    //Object picked up
    public static event Action<GameObject> OnObjectPickedUp;
    //Object put down
    public static event Action OnObjectPutDown;
    //public static event Action OnPlayerPuttingDown
    
    public static void TriggerOnPlayerCarryingModeActivated() => OnPlayerCarryingModeActivated?.Invoke();
    public static void TriggerOnPlayerCarryingModeDeactivated() => OnPlayerCarryingModeDeactivated?.Invoke();
    public static void TriggerOnPlayerPuttingDownModeActivated() => OnPlayerPuttingDownModeActivated?.Invoke();
    public static void TriggerOnPLayerPuttingDownModeDeactivated() => OnPlayerPuttingDownModeDeactivated?.Invoke();
    public static void TriggerOnObjectPickedUp(GameObject pickedObject) => OnObjectPickedUp?.Invoke(pickedObject);
    public static void TriggerOnObjectPutDown() => OnObjectPutDown?.Invoke();
    //////

    //Player Move Signals
    public static event Action OnPlayerWalkModeActivated;
    public static event Action OnPlayerWalkModeDeactivated;

    public static void TriggerOnPlayerWalkModeActivated() => OnPlayerWalkModeActivated?.Invoke();
    public static void TriggerOnPLayerWalkModeDeactivated() => OnPlayerWalkModeDeactivated?.Invoke();


    // Code Signals
    public static event Action OnPickablePutOnRightSpot;
    public static event Action<int[]> OnCodeConfirmButtonPressed;
    public static void TriggerOnPickablePutOnRightSpot() => OnPickablePutOnRightSpot?.Invoke();
    public static void TriggerOnCodeConfirmButtonPressed(int[] codeNumbers) => OnCodeConfirmButtonPressed?.Invoke(codeNumbers);

    //Code Panel Signals
    public static event Action<int> OnPanelCodeButtonPressed;
    public static event Action OnExitCodeMatched;
    public static void TriggerOnPanelCodeButtonPressed(int digit) => OnPanelCodeButtonPressed?.Invoke(digit);
    public static void TriggerOnExitCodeMatched() => OnExitCodeMatched?.Invoke();


    // Railway Signals
    public static event Action OnTrainExitZoneEntered;
    public static event Action OnTrainExitZoneExited;
    public static void TriggerOnTrainExitZoneEntered() => OnTrainExitZoneEntered?.Invoke();
    public static void TriggerOnTrainExitZoneExited() => OnTrainExitZoneExited?.Invoke();

    // Pause Signals
    public static event Action<bool> OnPauseStateChanged;
    public static void TriggerOnPauseStateChanged(bool isPaused) => OnPauseStateChanged?.Invoke(isPaused);
}
