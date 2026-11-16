using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartTrainButton : Interactable
{
    protected override void Interact()
    {
        InteractiveSignals.TriggerOnTrainStart();
    }

}
