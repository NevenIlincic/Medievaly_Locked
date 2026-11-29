using Google.XR.Cardboard;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class RecenterHudButton : Interactable
{
    [SerializeField] private GameObject recenterText;
    [SerializeField] private float recenteringDuration = 5f;
    private bool pending = false;

    //Tutorial info
    private bool isTutorialStepCompleted = false;
    public event Action OnRecenterButtonPressed;
    private void TriggerOnRecenterButtonPressed() => OnRecenterButtonPressed?.Invoke();
    protected override void Interact()
    {
        if (pending) { return; }
        pending = true;
        recenterText.SetActive(true);
        AudioManager.Instance.PlayHudInteractSound();
        StartCoroutine(HandleRecentering(recenteringDuration));
    }

    private IEnumerator HandleRecentering(float delay)
    {
        yield return new WaitForSeconds(delay);
#if !UNITY_EDITOR
        Api.Recenter();
#endif
        recenterText.SetActive(false);
        pending = false;
        if (isTutorial && !isTutorialStepCompleted)
        {
            isTutorialStepCompleted = true;
            TriggerOnRecenterButtonPressed();
        }
    }
}
