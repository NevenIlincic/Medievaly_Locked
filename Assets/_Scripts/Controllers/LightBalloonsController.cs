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

    public void DestroyUnnecessaryBottles(int secondCodeNumber)
    {
        int numBottlesToDestroy = 9 - secondCodeNumber;
        Transform holderTransform = lightBalloonsHolder.transform;
        List<GameObject> blueBottlesGameObjects = new List<GameObject>();
        foreach (Transform bottleTransform in holderTransform)
        {
            blueBottlesGameObjects.Add(bottleTransform.gameObject);
        }
        numBottlesToDestroy = Mathf.Min(numBottlesToDestroy, blueBottlesGameObjects.Count);
        for (int i = 0; i < numBottlesToDestroy; i++)
        {
            int randomIndex = Random.Range(0, blueBottlesGameObjects.Count);
            GameObject bottleToDestroy = blueBottlesGameObjects[randomIndex];
            blueBottlesGameObjects.RemoveAt(randomIndex);
            Destroy(bottleToDestroy);
        }
    }
}
