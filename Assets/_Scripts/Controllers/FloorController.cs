using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorController : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject teleportMarker;
    [SerializeField] private GameObject placeMarker;
    [SerializeField] private string floorLayerName = "Floor";
    [SerializeField] private string interactiveLayerName = "Interactive";

    private void Awake()
    {
        InteractiveSignals.OnRailwayButtonPressed += OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnRailwayButtonPressed -= OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;
    }

    private void Start()
    {
        if (teleportMarker != null)
        {
            teleportMarker.SetActive(false);
        }
        if (placeMarker != null)
        {
            placeMarker.SetActive(false);
        }
    }

    public void ChangeToFloorLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(floorLayerName);
        teleportMarker.SetActive(false);
        placeMarker.SetActive(false);
    }
    public void ChangeToInteractiveLayerMask()
    {
        floor.layer = LayerMask.NameToLayer(interactiveLayerName);
    }

    public void OnObjectPutDown()
    {
        ChangeToFloorLayerMask();
    }

    public void OnRailwayButtonPressed()
    {
        ChangeToFloorLayerMask();
    }
}
