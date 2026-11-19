using Google.XR.Cardboard;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class RecenterHudButton : Interactable
{
    [SerializeField] private GameObject recenterText;
    private bool pending = false;

    protected override void Interact()
    {
        if (pending) { return; }
        pending = true;
        recenterText.SetActive(true);
        StartCoroutine(HandleRecentering(5f));
    }

    private IEnumerator HandleRecentering(float delay)
    {
        yield return new WaitForSeconds(delay);
#if !UNITY_EDITOR
        Api.Recenter();
#endif
        recenterText.SetActive(false);
        pending = false;
    }
}
