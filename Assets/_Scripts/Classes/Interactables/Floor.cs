using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floor : Interactable
{
    [SerializeField] private GameObject player;
    private Player playerInfoScript;

    private void Awake()
    {
        base.Awake();
        playerInfoScript = player.GetComponent<Player>();
    }

    protected override void Interact()
    {
        if (playerInfoScript == null) { return; }
        if (playerInfoScript.hasValidTeleportPoint)
        {
            Vector3 teleportPoint = playerInfoScript.teleportPoint;
            Vector3 newPlayerPosition = new Vector3(teleportPoint.x, player.transform.position.y, teleportPoint.z);
            player.transform.position = newPlayerPosition;

            Debug.Log("USPESNO TELEPORTOVAN!");
        }
    }

}
