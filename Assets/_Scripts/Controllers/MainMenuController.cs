using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private NextScene nextScene = NextScene.NormalGame;
    [SerializeField] private string fadeInTriggerName = "Fade_In";

    [Header("Buttons")]
    [SerializeField] private StartGameHudButton startGameButtonScript;
    [SerializeField] private TutorialHudButton tutorialButtonScript;
    [SerializeField] private ExitApplicationButton exitApplicationButton;

    [SerializeField] private FadeInOutController fadeInOutController;


    private void Awake()
    {
        startGameButtonScript.OnStartButtonPressed += OnStartButtonPressed;
        tutorialButtonScript.OnTutorialButtonPressed += OnTutorialButtonPressed;
    }

    private void Start()
    {
        fadeInOutController.PlayFadeOutEffect();
    }

    private void OnDestroy()
    {
        startGameButtonScript.OnStartButtonPressed -= OnStartButtonPressed;
        tutorialButtonScript.OnTutorialButtonPressed -= OnTutorialButtonPressed;
    }

    private void OnStartButtonPressed()
    {
        nextScene = NextScene.NormalGame;
        fadeInOutController.PlayFadeInEffect(nextScene);
        Interactable.DisableInteractable(startGameButtonScript.gameObject);
        Interactable.DisableInteractable(tutorialButtonScript.gameObject);
        Interactable.DisableInteractable(exitApplicationButton.gameObject);

    }

    private void OnTutorialButtonPressed()
    {
        nextScene = NextScene.Tutorial;
        fadeInOutController.PlayFadeInEffect(nextScene);
        Interactable.DisableInteractable(startGameButtonScript.gameObject);
        Interactable.DisableInteractable(tutorialButtonScript.gameObject);
        Interactable.DisableInteractable(exitApplicationButton.gameObject);
    }

}
