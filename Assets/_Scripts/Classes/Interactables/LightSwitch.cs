using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;


public class LightSwitch : Interactable
{
    [SerializeField] private float turnedOnAngle = 45f;
    [SerializeField] private float turnedOffAngle = 135f;
    private bool isLightOn = true;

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

    protected override void Interact()
    {
        AudioManager.Instance.PlaySwitchSound();
        if (isLightOn)
        {
            TurnLightOff();
        }
        else
        {
            TurnLightOn();
        }

    }

    private void TurnLightOn()
    {
        isLightOn = true;
        ApplyRotation(turnedOnAngle);
        InteractiveSignals.TriggerOnLightTurnedOn();
    }
    private void TurnLightOff()
    {
        isLightOn = false;
        ApplyRotation(turnedOffAngle);
        InteractiveSignals.TriggerOnLightTurnedOff();
    }

    private void ApplyRotation(float xAngle)
    {
        transform.localRotation = Quaternion.Euler(xAngle, baseY, baseZ);
    }
}
