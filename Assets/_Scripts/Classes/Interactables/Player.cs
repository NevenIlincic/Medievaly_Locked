using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class Player : Interactable
{
    [SerializeField] private SplineContainer railwayPathContainer;

    public bool isWalkModeActivated { get; private set; } = false;
    public bool isCarryingModeActivated { get; private set; } = false;
    public bool isPuttingDownModeActivated { get; private set; } = false;
    public bool isCarryingObject { get; private set; } = false;

    public bool hasValidTeleportPoint { get; private set; } = false;
    public Vector3 teleportPoint { get; private set; }

    public Vector3 railwayStartPoint { get; private set; }

    //private void Awake()
    //{
    //    Spline railwayPath = railwayPathContainer.Spline;

    //    Vector3 localStartPoint = (Vector3)railwayPath[0].Position;
    //    railwayStartPoint = railwayPathContainer.transform.TransformPoint(localStartPoint);
    //}

    private void Start()
    {
        Spline railwayPath = railwayPathContainer.Spline;

        Vector3 localStartPoint = (Vector3)railwayPath[0].Position;
        railwayStartPoint = railwayPathContainer.transform.TransformPoint(localStartPoint);
    }
    protected override void Interact()
    {
     
    }

    public void ActivateWalkMode()
    {
        isWalkModeActivated = true;
    }
    public void DeactivateWalkMode()
    {
        SetNonValidTeleportPoint();
        isWalkModeActivated = false;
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


}
