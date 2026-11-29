using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameHudButton : Interactable
{
    public event Action OnStartButtonPressed;
    private void TriggerOnStartButtonPressed() => OnStartButtonPressed?.Invoke();
    protected override void BeforeInteract()
    {
        
    }

    protected override void Interact()
    {
        TriggerOnStartButtonPressed();
        AudioManager.Instance.PlayHudInteractSound();
    }
}
