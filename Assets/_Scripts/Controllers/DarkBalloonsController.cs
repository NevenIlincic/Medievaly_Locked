using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DarkBalloonsController : MonoBehaviour
{
    [SerializeField] private GameObject darkBalloonsHolder;

    private void Start()
    {
        HideBalloons();
    }
    private void OnEnable()
    {
        InteractiveSignals.OnLightTurnedOn += HideBalloons;
        InteractiveSignals.OnLightTurnedOff += ShowBalloons;
    }
    private void OnDisable()
    {
        InteractiveSignals.OnLightTurnedOn -= HideBalloons;
        InteractiveSignals.OnLightTurnedOff -= ShowBalloons;
    }

    private void ShowBalloons()
    {
        darkBalloonsHolder.SetActive(true);
    }
    private void HideBalloons()
    {
        darkBalloonsHolder.SetActive(false);
    }
}
