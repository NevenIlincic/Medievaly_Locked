using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightBalloonsController : MonoBehaviour
{
    [SerializeField] private GameObject lightBalloonsHolder;

    private void Start()
    {
        ShowBalloons();
    }

    private void OnEnable()
    {
        InteractiveSignals.OnLightTurnedOn += ShowBalloons;
        InteractiveSignals.OnLightTurnedOff += HideBalloons;
    }
    private void OnDisable()
    {
        InteractiveSignals.OnLightTurnedOn -= ShowBalloons;
        InteractiveSignals.OnLightTurnedOff -= HideBalloons;
    }

    private void ShowBalloons()
    {
        lightBalloonsHolder.SetActive(true);
    }
    private void HideBalloons()
    {
        lightBalloonsHolder.SetActive(false);
    }
}
