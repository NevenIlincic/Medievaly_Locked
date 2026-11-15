using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightButton : Interactable
{
    [SerializeField] private Light playerFlashlight;
    private bool isEnabled = false;

    private void Start()
    {
        TurnOff();
    }

    protected override void Interact()
    {
        Debug.Log("INTEREAGUJE!");
        if (isEnabled)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
    }

    private void TurnOn()
    {
        isEnabled = true;
        playerFlashlight.enabled = true;
    }
    private void TurnOff()
    {
        isEnabled = false;
        playerFlashlight.enabled = false; 
    }
}
