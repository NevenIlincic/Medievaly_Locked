using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsHudHeightButton : Interactable
{
    public event Action<float> OnHudHeightChanged;
    private void TriggerOnHudHeightChanged(float amount) => OnHudHeightChanged?.Invoke(amount);

    [SerializeField] private float heightStep;
    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        TriggerOnHudHeightChanged(heightStep);
        AudioManager.Instance.PlayHudInteractSound();
    }
}
