using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Interactable
{
    public bool isWalkModeActivated { get; private set; } = false;

    public bool hasValidTeleportPoint { get; private set; } = false;
    public Vector3 teleportPoint { get; private set; }


    protected override void Interact()
    {
     
    }

    public void ActivateWalkMode()
    {
        isWalkModeActivated = true;
    }
    public void DeactivateWalkMode()
    {
        isWalkModeActivated = false;
    }

    public void SetValidTeleportPoint(Vector3 newTeleportPoint)
    {
        teleportPoint = newTeleportPoint;
        hasValidTeleportPoint = true;
    }

    public void SetNonValidTeleportPoint()
    {
        hasValidTeleportPoint = false;
    }
}
