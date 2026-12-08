using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floor : Interactable
{
    [SerializeField] private GameObject player;
    [SerializeField] private Camera camera;
    [SerializeField] private float headPitchActivationAngle = 50.0f;
    private Player playerInfoScript;
    private CameraController cameraController;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        playerInfoScript = player.GetComponent<Player>();
        cameraController = camera.GetComponent<CameraController>();
    }

    private void LateUpdate()
    {
        if (cameraController.GetHeadPitch() >= headPitchActivationAngle)
        {
            gazeDuration = 0f;
        }
    }
    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        if (playerInfoScript == null || cameraController == null || cameraController.GetHeadPitch() >= headPitchActivationAngle || playerInfoScript.isGamePaused) {
            gazeDuration = 0f;
            return; 
        }
        if (playerInfoScript.hasValidTeleportPoint)
        {
            Vector3 teleportPoint = playerInfoScript.teleportPoint;
            Vector3 newPlayerPosition = new Vector3(teleportPoint.x, player.transform.position.y, teleportPoint.z);
            player.transform.position = newPlayerPosition;
            AudioManager.Instance.PlayWalkSound();
        }
        else if (playerInfoScript.hasValidPlacePoint && playerInfoScript.carryingObject != null)
        {
            PutObjectDown(playerInfoScript.carryingObject);
        }
    }

    private void PutObjectDown(GameObject carryingObject)
    {
        PickableObject carryingObjectScript = carryingObject.GetComponent<PickableObject>();
        if (carryingObjectScript != null)
        {
            carryingObjectScript.PutObjectDown();
        }
    }

}
