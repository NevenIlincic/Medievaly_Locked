using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainBackAndForthMovementSwitch : Interactable
{
    public event Action<bool> OnSwitchChanged;
    private bool isForwardDirection = true;
    private void TriggerOnSwitchChanged(bool isForward) => OnSwitchChanged?.Invoke(isForward);

    [SerializeField] private float turnedOffAngle = 75f;
    [SerializeField] private float turnedOnAngle = 145f;

    private bool isOn = false;
    private float baseY;
    private float baseZ;

    protected override void Awake()
    {
        base.Awake();
        Vector3 initialEuler = transform.localEulerAngles;
        baseY = initialEuler.y;
        baseZ = initialEuler.z;

        ApplyRotation(turnedOnAngle);
    }

    protected override void BeforeInteract()
    {
        
    }

    protected override void Interact()
    {
        AudioManager.Instance.PlaySwitchSound();
        isForwardDirection = !isForwardDirection;
        if (isForwardDirection)
        {
            ApplyRotation(turnedOnAngle);
        }
        else
        {
            ApplyRotation(turnedOffAngle);
        }
        TriggerOnSwitchChanged(isForwardDirection);
    }

    public void ApplyRotation(float xAngle)
    {
        transform.localRotation = Quaternion.Euler(xAngle, baseY, baseZ);
    }

    public void TurnOffManually()
    {
        isOn = false;
        ApplyRotation(turnedOffAngle);
    }
    public void TurnOnManually()
    {
        isOn = true;
        ApplyRotation(turnedOnAngle);
    }
}
