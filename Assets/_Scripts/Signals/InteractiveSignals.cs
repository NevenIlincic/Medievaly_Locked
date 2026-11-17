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
}
