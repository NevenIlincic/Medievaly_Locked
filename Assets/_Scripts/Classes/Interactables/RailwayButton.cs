using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailwayButton : Interactable
{
    private bool canPress = true;
    protected override void Interact()
    {
        if (canPress)
        {
            InteractiveSignals.TriggerOnRailwayButtonPressed();
        }
    }

    public void SetCanPress(bool _canPress)
    {
        canPress = _canPress;
    }
}
