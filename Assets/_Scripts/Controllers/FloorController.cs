using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorController : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject teleportMarker;
    [SerializeField] private string floorLayerName = "Floor";
    [SerializeField] private string interactiveLayerName = "Interactive";

    private void Start()
    {
        if (teleportMarker != null)
        {
            teleportMarker.SetActive(false);
        }
    }

    public void ChangeToFloorLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(floorLayerName);
        teleportMarker.SetActive(false);
    }
    public void ChangeToInteractiveLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(interactiveLayerName);
    }
}
