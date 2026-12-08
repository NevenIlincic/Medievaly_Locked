using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseGameHudButton : Interactable
{
    private bool isActive = false;
    [SerializeField] private GameObject pausedRect;
    [SerializeField] private Material pauseMaterial;
    [SerializeField] private Material resumeMaterial;
    protected override void Interact()
    {
        isActive = !isActive;
        pausedRect.SetActive(isActive);
        if (isActive)
        {
            buttonIconRenderer.material = resumeMaterial;
        }
        else
        {
            buttonIconRenderer.material = pauseMaterial;
        }
            InteractiveSignals.TriggerOnPauseStateChanged(isActive);
    }
}
