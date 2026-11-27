using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] private FadeInOutController fadeInOutController;


    private void Awake()
    {
        InteractiveSignals.OnExitCodeMatched += OnExitCodeMatched;
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnExitCodeMatched -= OnExitCodeMatched;
    }
    private void Start()
    {
        fadeInOutController.PlayFadeOutEffect();
    }

    private void OnExitCodeMatched()
    {
        ///Dodati zvuk otvaranja vrata
        fadeInOutController.PlayFadeInEffect(NextScene.MainMenu);
    }

}
