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

    private SpriteRenderer teleportMarkerSpriteRenderer;
    private SpriteRenderer placeMarkerSpriteRenderer;

    private void Awake()
    {
        InteractiveSignals.OnRailwayButtonPressed += OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPutDown += OnObjectPutDown;
        InteractiveSignals.OnPauseStateChanged += OnPauseStateChanged;
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnRailwayButtonPressed -= OnRailwayButtonPressed;
        InteractiveSignals.OnObjectPutDown -= OnObjectPutDown;
        InteractiveSignals.OnPauseStateChanged -= OnPauseStateChanged;
    }

    private void Start()
    {
        if (teleportMarker != null)
        {
            teleportMarkerSpriteRenderer = teleportMarker.GetComponent<SpriteRenderer>();
            teleportMarker.SetActive(false);
        }
        if (placeMarker != null)
        {
            placeMarkerSpriteRenderer = placeMarker.GetComponent<SpriteRenderer>();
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

    public void ShouldRenderMarkers(bool shouldRender)
    {
        if ( teleportMarkerSpriteRenderer != null)
        {
            teleportMarkerSpriteRenderer.enabled = shouldRender; 
        }
        if (placeMarkerSpriteRenderer != null)
        {
            placeMarkerSpriteRenderer.enabled = shouldRender;
        }
    }

    private void OnPauseStateChanged(bool isPaused)
    {
        ShouldRenderMarkers(!isPaused);
    }
}
