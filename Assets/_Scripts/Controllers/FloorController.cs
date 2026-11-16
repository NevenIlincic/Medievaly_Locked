using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorController : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private string floorLayerName = "Floor";
    [SerializeField] private string interactiveLayerName = "Interactive";
 
    public void ChangeToFloorLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(floorLayerName);
    }
    public void ChangeToInteractiveLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(interactiveLayerName);
    }
}
