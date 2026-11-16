using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Splines;

public class RailwayController : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject trainPlaceholder;

    private Player playerInfoScript;
    private PositionConstraint playerPositionConstraint;
    private SplineAnimate splineAnimate;

    private bool isPlayerOnTrain = false;
    private void Awake()
    {
        if (player != null)
        {
            playerInfoScript = player.GetComponent<Player>();
            playerPositionConstraint = player.GetComponent<PositionConstraint>();
        }
        if (trainPlaceholder != null)
        {
            splineAnimate = trainPlaceholder.GetComponent<SplineAnimate>();
        }
    }

    private void LateUpdate()
    {
        if (!isPlayerOnTrain) { return; }
        player.transform.position = trainPlaceholder.transform.position; 
    }

    private void OnEnable()
    {
        InteractiveSignals.OnRailwayButtonPressed += MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart += StartTrain;
        InteractiveSignals.OnTrainStop += StopTrain;
    }

    private void OnDisable()
    {
        InteractiveSignals.OnRailwayButtonPressed -= MovePlayerOnRailway;
        InteractiveSignals.OnTrainStart -= StartTrain;
        InteractiveSignals.OnTrainStop -= StopTrain;
    }
    private void MovePlayerOnRailway()
    {
        player.transform.position = trainPlaceholder.transform.position;
        playerPositionConstraint.constraintActive = true;
    }



    private void StartTrain()
    {
        if (splineAnimate != null)
        {
            splineAnimate.Play();
        }
    }
    private void StopTrain()
    {
        if (splineAnimate != null)
        {
            splineAnimate.Pause();
        }
    }
}
