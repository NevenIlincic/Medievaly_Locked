using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsGazeTimeButton : Interactable
{
    public event Action<float> OnGazeTimeChanged;
    private void TriggerOnGazeTimeChanged(float amount) => OnGazeTimeChanged?.Invoke(amount);

    [SerializeField] private float timeStep;

    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        TriggerOnGazeTimeChanged(timeStep);
        AudioManager.Instance.PlayHudInteractSound();
    }
}
