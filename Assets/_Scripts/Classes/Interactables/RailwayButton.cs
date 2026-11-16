using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailwayButton : Interactable
{
    protected override void Interact()
    {
        InteractiveSignals.TriggerOnRailwayButtonPressed();
    }
}
