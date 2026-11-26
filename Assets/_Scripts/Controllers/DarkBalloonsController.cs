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

    public void DestroyUnnecessaryBottles(int firstCodeNumber)
    {
        int numBottlesToDestroy = 9 - firstCodeNumber;
        Transform holderTransform = darkBalloonsHolder.transform;
        List<GameObject> redBottlesGameObjects = new List<GameObject>();
        foreach (Transform bottleTransform in holderTransform)
        {
            redBottlesGameObjects.Add(bottleTransform.gameObject);
        }
        numBottlesToDestroy = Mathf.Min(numBottlesToDestroy, redBottlesGameObjects.Count);
        for (int i = 0; i < numBottlesToDestroy; i++) 
        {
            int randomIndex = Random.Range(0, redBottlesGameObjects.Count);
            GameObject bottleToDestroy = redBottlesGameObjects[randomIndex];
            redBottlesGameObjects.RemoveAt(randomIndex);
            Destroy(bottleToDestroy);
        }
    }
}
