using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialHudButton : Interactable
{
    public event Action OnTutorialButtonPressed;
    private void TriggerOnTutorialButtonPressed() => OnTutorialButtonPressed?.Invoke();
    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        TriggerOnTutorialButtonPressed();
        AudioManager.Instance.PlayHudInteractSound();
    }
}
