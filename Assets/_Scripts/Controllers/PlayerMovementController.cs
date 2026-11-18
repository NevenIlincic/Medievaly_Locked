using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private float maxTeleportDistance = 3.0f;
    [SerializeField] private float headPitchActivationAngle = 50.0f;
    [SerializeField] private LayerMask floorLayer;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject teleportMarker;

    private CameraController cameraController;

    private Player playerInfoScript;

 
    private void Start()
    {
        playerInfoScript = GetComponent<Player>();
        cameraController = playerCamera.GetComponent<CameraController>();
    }

    // Update is called once per frame
    void Update()
    {
      
        if (!playerInfoScript.isWalkModeActivated) {
            //playerInfoScript.SetNonValidTeleportPoint();
            return; 
        }
        if (cameraController.GetHeadPitch() >= headPitchActivationAngle) { 
            teleportMarker.SetActive(false);
            return; 
        }
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit rayHit;

        if (Physics.Raycast(ray, out rayHit, maxTeleportDistance, floorLayer))
        {
            Vector3 teleportPoint = rayHit.point;
            playerInfoScript.SetValidTeleportPoint(teleportPoint);

            HandleTeleportMarker(teleportPoint, rayHit);
        }
        else
        {
            teleportMarker.SetActive(false);
            playerInfoScript.SetNonValidTeleportPoint();
        }
    }

    private void HandleTeleportMarker(Vector3 teleportPoint, RaycastHit rayHit)
    {
        if (teleportMarker != null)
        {
            if (!teleportMarker.activeSelf) { teleportMarker.SetActive(true); }

            teleportMarker.transform.position = teleportPoint + rayHit.normal * 0.02f;
            teleportMarker.transform.rotation = Quaternion.LookRotation(-rayHit.normal);
        }
    }
}
