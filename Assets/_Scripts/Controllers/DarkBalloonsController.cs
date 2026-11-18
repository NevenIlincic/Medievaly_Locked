using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DarkBalloonsController : MonoBehaviour
{
    [SerializeField] private GameObject[] darkBalloons;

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
        foreach (GameObject balloon in darkBalloons)
        {
            balloon.SetActive(true);
        }
    }
    private void HideBalloons()
    {
        foreach (GameObject balloon in darkBalloons)
        {
            balloon.SetActive(false);
        }
    }
}
