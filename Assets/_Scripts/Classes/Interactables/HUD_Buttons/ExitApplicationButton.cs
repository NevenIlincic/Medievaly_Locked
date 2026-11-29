using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitApplicationButton : Interactable
{
    [SerializeField] private FadeInOutController fadeInOutController;

    public event Action OnExitAppliactionButtonPressed;
    private void TriggerOnExitApplicationButtonPressed() => OnExitAppliactionButtonPressed?.Invoke();
    protected override void Interact()
    {
        fadeInOutController.PlayFadeInEffect(NextScene.MainMenu);
        AudioManager.Instance.PlayHudInteractSound();
        TriggerOnExitApplicationButtonPressed();
        //#if UNITY_EDITOR
        //    UnityEditor.EditorApplication.isPlaying = false;
        //#else
        //    Application.Quit();
        //#endif
    }


}
