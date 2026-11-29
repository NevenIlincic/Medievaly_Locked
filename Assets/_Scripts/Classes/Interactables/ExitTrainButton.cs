using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitTrainButton : Interactable
{

    protected override void Interact()
    {
        AudioManager.Instance.PlayHudInteractSound();
        InteractiveSignals.TriggerOnTrainExit();
    }
}
