using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PickableObject : Interactable
{

    [Header("Parent Objects")]
    [SerializeField] private GameObject playerObjectPlaceholder;
    [SerializeField] private GameObject player;

    private BoxCollider boxCollider;

    private Player playerInfoScript;
    protected override void Awake()
    {
        base.Awake();
        isPickable = true;
        boxCollider = GetComponent<BoxCollider>();
    }

    protected override void Start()
    {
        base.Start();
        playerInfoScript = player.GetComponent<Player>();
    }

    protected override void Interact()
    {
        if (!playerInfoScript.isCarryingModeActivated || playerInfoScript.isCarryingObject) { return; }

        boxCollider.enabled = false;
        playerInfoScript.SetIsCarryingObject(true);

        transform.SetParent(playerObjectPlaceholder.transform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = initialScale * scaleMultiplier;
        InteractiveSignals.TriggerOnObjectPickedUp(gameObject);

    }

    public void PutObjectDown()
    {
        Vector3 placePoint = playerInfoScript.placePoint;
        float placePointY = initialPosition.y;
        Vector3 newObjectPosition = new Vector3(placePoint.x, placePointY, placePoint.z);

        gameObject.transform.SetParent(null);
        gameObject.transform.position = newObjectPosition;
        gameObject.transform.rotation = player.transform.rotation;
        gameObject.transform.localScale = initialScale;
        
        boxCollider.enabled = true;

        playerInfoScript.SetIsCarryingObject(false);

        InteractiveSignals.TriggerOnObjectPutDown();
    }

    protected override bool ShouldShowOutline()
    {
        return playerInfoScript.isCarryingModeActivated && playerInfoScript.carryingObject == null;
    }

}
