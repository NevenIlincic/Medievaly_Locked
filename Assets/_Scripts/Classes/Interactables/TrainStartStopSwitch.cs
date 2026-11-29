using UnityEngine;

public class TrainStartStopSwitch : Interactable
{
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

        ApplyRotation(turnedOffAngle);
    }
    protected override void BeforeInteract()
    {
        
    }

    protected override void Interact()
    {
        isOn = !isOn;
        AudioManager.Instance.PlaySwitchSound();
        if (isOn)
        {
            ApplyRotation(turnedOnAngle);
            InteractiveSignals.TriggerOnTrainStart();
        }
        else
        {
            ApplyRotation(turnedOffAngle);
            InteractiveSignals.TriggerOnTrainStop();
        }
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
