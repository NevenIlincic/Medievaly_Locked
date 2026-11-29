using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightButton : Interactable
{
    [SerializeField] private Light playerFlashlight;
    private bool isEnabled = false;

    //Tutorial info
    private bool isTutorialStepCompleted = false;
    public event Action OnFlashlightTurnedOff;
    private void TriggerOnFlashlightTurnedOff() => OnFlashlightTurnedOff?.Invoke();

    protected override void Start()
    {
        base.Start();
        isEnabled = false;
        playerFlashlight.enabled = false;
        //TurnOff();
    }

    protected override void Interact()
    {
        if (isEnabled)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
        AudioManager.Instance.PlayFlashlightSound();
    }

    private void TurnOn()
    {
        isEnabled = true;
        playerFlashlight.enabled = true;
        SetActiveMaterial();
    }
    private void TurnOff()
    {
        isEnabled = false;
        playerFlashlight.enabled = false;
        SetNotActiveMaterial();
        if (isTutorial)
        {
            TriggerOnFlashlightTurnedOff();
        }

    }

    public void SetTutorialStepCompleted(bool isCompleted)
    {
        isTutorialStepCompleted = isCompleted;
    }
    public bool GetTutorialStepCompleted()
    {
        return isTutorialStepCompleted;
    }
}
