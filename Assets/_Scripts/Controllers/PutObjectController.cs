using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GameObject))]
public class PutObjectController : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private float maxRange = 1.0f;
    [SerializeField] private float headPitchActivationAngle = 50.0f;
    [SerializeField] private LayerMask floorLayer;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject placeMarker;

    //Scripts
    private CameraController cameraController;
    [SerializeField] private Player playerInfoScript;

    private void Awake()
    {
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;
    }
    private void Start()
    {
        //playerInfoScript = GetComponent<Player>();
        cameraController = playerCamera.GetComponent<CameraController>();
    }

    // Update is called once per frame
    void Update()
    {

        if (!playerInfoScript.isPuttingDownModeActivated)
        {
            placeMarker.SetActive(false);
            return;
        }
        if (cameraController.GetHeadPitch() >= headPitchActivationAngle)
        {
            placeMarker.SetActive(false);
            return;
        }
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit rayHit;

        if (Physics.Raycast(ray, out rayHit, maxRange, floorLayer))
        {
            Vector3 placingPoint = rayHit.point;
            playerInfoScript.SetValidPlacePoint(placingPoint);

            HandlePlaceMarker(placingPoint, rayHit);
        }
        else
        {
            placeMarker.SetActive(false);
            playerInfoScript.SetNonValidPlacePoint();
        }
    }

    private void HandlePlaceMarker(Vector3 placePoint, RaycastHit rayHit)
    {
        if (placePoint != null)
        {
            if (!placeMarker.activeSelf) { placeMarker.SetActive(true); }

            placeMarker.transform.position = placePoint + rayHit.normal * 0.02f;
            placeMarker.transform.rotation = Quaternion.LookRotation(-rayHit.normal);
          
        }
    }

    private void OnObjectPutDown()
    {
        placeMarker.SetActive(false);
    }
}
