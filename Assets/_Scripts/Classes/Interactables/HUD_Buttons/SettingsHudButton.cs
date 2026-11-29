using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SettingsHudButton : Interactable
{

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Transform playerCameraTransform;
    [SerializeField] private float distanceOffset = 1.0f;

    private bool isActive = false;

    protected override void Interact()
    {
        AudioManager.Instance.PlayHudInteractSound();
        if (!isActive)
        {
            ShowSettingsPanel();
            SetActiveMaterial();
        }
        else
        {
            HideSettingsPanel();
            SetNotActiveMaterial();
        }
    }

    private void ShowSettingsPanel()
    {
        isActive = true;
        settingsPanel.SetActive(true);
        Vector3 panelPosition = playerCameraTransform.position +
            playerCameraTransform.up * distanceOffset +
            playerCameraTransform.forward * distanceOffset;
        panelPosition.y = playerCameraTransform.position.y;
        //settingsPanel.gameObject.transform.position = playerCameraTransform.position + 
        //    playerCameraTransform.up * distanceOffset +
        //    playerCameraTransform.forward * distanceOffset;

        settingsPanel.gameObject.transform.position = panelPosition;
        Vector3 direction = playerCameraTransform.position - transform.position;
        direction.y = 0f;

      
        Quaternion targetRotation = Quaternion.LookRotation(-direction.normalized, Vector3.up);
        settingsPanel.gameObject.transform.rotation = targetRotation;
  
    }
    private void HideSettingsPanel()
    {
        isActive = false;
        settingsPanel.SetActive(false);
    }
}
