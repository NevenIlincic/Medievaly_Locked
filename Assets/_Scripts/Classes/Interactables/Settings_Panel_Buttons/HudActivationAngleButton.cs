using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HudActivationAngleButton : Interactable
{
    public event Action<float> OnAngleChanged;
    private void TriggerOnAngleChanged(float step) => OnAngleChanged?.Invoke(step);

    [SerializeField] private float step = 5f;

    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        TriggerOnAngleChanged(step);
        AudioManager.Instance.PlayHudInteractSound();
    }
}
