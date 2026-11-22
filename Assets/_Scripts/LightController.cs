using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightController : MonoBehaviour
{
    [SerializeField] private Torch[] torches;

    private void Awake()
    {
        InteractiveSignals.OnLightTurnedOn += OnLightTurnedOn;
        InteractiveSignals.OnLightTurnedOff += OnLightTurnedOff;
    }

    private void OnDestroy()
    {
        InteractiveSignals.OnLightTurnedOn -= OnLightTurnedOn;
        InteractiveSignals.OnLightTurnedOff -= OnLightTurnedOff;
    }

    private void OnLightTurnedOn()
    {
        foreach (Torch torch in torches)
        {
            torch.TurnOn();
        }
    }
    private void OnLightTurnedOff()
    {
        foreach (Torch torch in torches)
        {
            torch.TurnOff();
        }
    }
}
