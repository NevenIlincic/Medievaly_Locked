using System.Collections;
using System.Collections.Generic;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.Splines;

public class Player : MonoBehaviour
{
    [SerializeField] private SplineContainer railwayPathContainer;

    //Modes
    public bool isWalkModeActivated { get; private set; } = false;
    public bool isCarryingModeActivated { get; private set; } = false;
    public bool isPuttingDownModeActivated { get; private set; } = false;
    public bool isCarryingObject { get; private set; } = false;

    //Points
    public bool hasValidPlacePoint { get; private set; } = false;
    public Vector3 placePoint { get; private set; } 

    public bool hasValidTeleportPoint { get; private set; } = false;
    public Vector3 teleportPoint { get; private set; }

    public Vector3 railwayStartPoint { get; private set; }

    //Other
    public GameObject? carryingObject;

    public bool isGamePaused { get; private set; }
    //private void Awake()
    //{
    //    Spline railwayPath = railwayPathContainer.Spline;

    //    Vector3 localStartPoint = (Vector3)railwayPath[0].Position;
    //    railwayStartPoint = railwayPathContainer.transform.TransformPoint(localStartPoint);
    //}
    private void Awake()
    {
        InteractiveSignals.OnRailwayButtonPressed += OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPickedUp += OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
        InteractiveSignals.OnPauseStateChanged += OnPauseStateChanged;
    }
    //protected override void Awake()
    //{
    //    InteractiveSignals.OnRailwayButtonPressed += OnRailwayButtonPressed;
    //    InteractiveSignals.OnObjectPickedUp += OnObjectPickedUp;
    //    InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
    //}
    private void OnDestroy()
    {
        InteractiveSignals.OnRailwayButtonPressed -= OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPickedUp -= OnObjectPickedUp;
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;
        InteractiveSignals.OnPauseStateChanged -= OnPauseStateChanged;
    }

    private void Start()
    {
        if (railwayPathContainer != null)
        {
            Spline railwayPath = railwayPathContainer.Spline;

            Vector3 localStartPoint = (Vector3)railwayPath[0].Position;
            railwayStartPoint = railwayPathContainer.transform.TransformPoint(localStartPoint);
        }
    }
    //protected override void Interact()
    //{
     
    //}

    public void ActivateWalkMode()
    {
        isWalkModeActivated = true;
    }
    public void DeactivateWalkMode()
    {
        isWalkModeActivated = false;
        SetNonValidTeleportPoint();
    }
    public void ActivateCarryingMode()
    {
        isCarryingModeActivated = true;
    }
    public void DeactivateCarryingMode()
    {
        isCarryingModeActivated = false;
    }

    public void ActivatePuttingDownMode()
    {
        isPuttingDownModeActivated = true;
    }
    public void DeactivatePuttingDownMode()
    {
        SetNonValidPlacePoint();
        isPuttingDownModeActivated = false;
    }

    public void SetIsCarryingObject(bool isCarrying)
    {
        isCarryingObject = isCarrying;
    }


    public void SetValidTeleportPoint(Vector3 newTeleportPoint)
    {
        SetTeleportationPoint(newTeleportPoint);
        hasValidTeleportPoint = true;
    }

    public void SetTeleportationPoint(Vector3 newTeleportPoint)
    {
        teleportPoint = newTeleportPoint;
    }

    public void SetNonValidTeleportPoint()
    {
        hasValidTeleportPoint = false;
    }

    public void SetRailwayStartPoint(Vector3 newRailwayStartPoint)
    {
        railwayStartPoint = newRailwayStartPoint;
    }
    ///Placing objects
    public void SetValidPlacePoint(Vector3 newPlacePoint)
    {
        SetPlacingPoint(newPlacePoint);
        hasValidPlacePoint = true;
    }

    public void SetPlacingPoint(Vector3 newPlacePoint)
    {
        placePoint = newPlacePoint;
    }

    public void SetNonValidPlacePoint()
    {
        hasValidPlacePoint = false;
    }

    private void OnObjectPickedUp(GameObject pickedObject)
    {
        carryingObject = pickedObject;
    }
    private void OnObjectPutDown()
    {
        DeactivatePuttingDownMode();
        carryingObject = null;
    }

    private void OnRailwayButtonPressed()
    {
        DeactivateWalkMode();
        DeactivatePuttingDownMode();
    }

    private void OnPauseStateChanged(bool isPaused)
    {
        isGamePaused = isPaused;
        AudioListener.pause = isGamePaused;
        if (isGamePaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1.0f;
        }
    }

}
