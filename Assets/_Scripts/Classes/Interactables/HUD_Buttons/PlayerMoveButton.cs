using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveButton : Interactable
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject floorControllerObject;

    private Player playerScript;
    private FloorController floorController;

    private void Awake()
    {
        base.Awake();
        playerScript = player.GetComponent<Player>();
        floorController = floorControllerObject.GetComponent<FloorController>();
    }

    protected override void Interact()
    {
        if (playerScript == null) { return; }

        if (playerScript.isWalkModeActivated)
        {
            floorController.ChangeToFloorLayerMask();
            playerScript.DeactivateWalkMode();
        }
        else
        {
            floorController.ChangeToInteractiveLayerMask();
            playerScript.ActivateWalkMode();
        }
    }


}
