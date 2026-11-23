using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailwayButton : Interactable
{
    private bool canPress = true;
    private BoxCollider boxCollider;

    protected override void Awake()
    {
        base.Awake();
        boxCollider = GetComponent<BoxCollider>();

    }
    protected override void Interact()
    {
        if (canPress)
        {
            canPress = false;
            InteractiveSignals.TriggerOnRailwayButtonPressed();
            OnPointerExit();
        }
    }

    public void SetCanPress(bool _canPress)
    {
        canPress = _canPress;
        if (boxCollider != null)
        {
            if (_canPress)
            {
                boxCollider.enabled = true;
            }
            else
            {
                boxCollider.enabled = false;
            }
        }
        //Debug.Log($"[RailwayButton] canPress={canPress}, colliderEnabled={boxCollider?.enabled}");
    }
}
