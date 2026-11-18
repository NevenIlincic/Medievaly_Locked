using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightBalloonsController : MonoBehaviour
{
    [SerializeField] private GameObject[] lightBalloons;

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
        foreach (GameObject balloon in lightBalloons)
        {
            balloon.SetActive(true);
        }
    }
    private void HideBalloons()
    {
        foreach (GameObject balloon in lightBalloons)
        {
            balloon.SetActive(false);
        }
    }
}
