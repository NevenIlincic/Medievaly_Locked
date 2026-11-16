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

    private CameraController cameraController;

    private Player playerInfoScript;

    private void Awake()
    {
        playerInfoScript = GetComponent<Player>();
        cameraController = playerCamera.GetComponent<CameraController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerInfoScript.isWalkModeActivated) { return; }
        if (cameraController.GetHeadPitch() >= headPitchActivationAngle) { return; }
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit rayHit;

        if (Physics.Raycast(ray, out rayHit, maxTeleportDistance, floorLayer))
        {
            Vector3 teleportPoint = rayHit.point;
            playerInfoScript.SetValidTeleportPoint(teleportPoint);
        }
        else
        {
            playerInfoScript.SetNonValidTeleportPoint();
        }
    }
}
