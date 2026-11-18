using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

[RequireComponent(typeof(PointLight))]
public class LightSwitch : Interactable
{
    [SerializeField] Light pointLight;
    private bool isLightOn = true;
    protected override void Interact()
    {
        if (isLightOn)
        {
            TurnLightOff();
        }
        else
        {
            TurnLightOn();
        }

    }

    private void TurnLightOn()
    {
        isLightOn = true;
        pointLight.enabled = true;
        InteractiveSignals.TriggerOnLightTurnedOn();
    }
    private void TurnLightOff()
    {
        isLightOn = false;
        pointLight.enabled = false;
        InteractiveSignals.TriggerOnLightTurnedOff();
    }
}
