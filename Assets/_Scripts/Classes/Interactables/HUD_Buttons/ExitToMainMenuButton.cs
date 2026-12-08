using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitToMainMenuButton : Interactable
{
    [SerializeField] private FadeInOutController fadeInOutController;

    public event Action OnExitToMainMenuButtonPressed;
    private void TriggerOnExitToMainMenuButtonPressed() => OnExitToMainMenuButtonPressed?.Invoke();
    protected override void Interact()
    {
        fadeInOutController.PlayFadeInEffect(NextScene.MainMenu);
        AudioManager.Instance.PlayHudInteractSound();
        InteractiveSignals.TriggerOnPauseStateChanged(false);
        TriggerOnExitToMainMenuButtonPressed();
        
    }

}
