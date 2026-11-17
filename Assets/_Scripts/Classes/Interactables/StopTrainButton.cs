using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopTrainButton : Interactable
{
    protected override void Interact()
    {
        InteractiveSignals.TriggerOnTrainStop();
    }

}
