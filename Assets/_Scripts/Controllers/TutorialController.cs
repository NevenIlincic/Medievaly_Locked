using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private LightController lightController;
    [SerializeField] private FadeInOutController fadeInOutController;

    [SerializeField] private GameObject[] tutorialStepObjects;

    [SerializeField] private GameObject nextHudPageButton;
    [SerializeField] private RecenterHudButton recenterHudButton;
    [SerializeField] private GameObject moveStepGameObject;
    [SerializeField] private FlashlightButton flashlightHudButton;
    [Header("Flashlight Step")]
    [SerializeField] private GameObject darkBalloonsHolder;
    [SerializeField] private GameObject lightBalloonsHolder;
    [SerializeField] private GameObject lightBulbSprite;
    [Header("Interaction Step")]
    [SerializeField] private PickableObject pickableObject;
    [SerializeField] private GameObject codePanel;
    [SerializeField] private GameObject lightSwitch;
    [Header("Placing object down Step")]
    [SerializeField] private GameObject placeDownStepGameObject;

    private int currentStep = 0;
    private void Start()
    {
        recenterHudButton.OnRecenterButtonPressed += OnRecenterButtonPressed;
        flashlightHudButton.OnFlashlightTurnedOff += OnFlashlightTurnedOff;
        pickableObject.OnObjectPickedUp += OnObjectPickedUp;
        InteractiveSignals.OnExitCodeMatched += OnExitCodeMatched;

        nextHudPageButton.SetActive(false);
        tutorialStepObjects[currentStep].gameObject.SetActive(true);
        moveStepGameObject.SetActive(false);
        pickableObject.gameObject.SetActive(false);
        codePanel.SetActive(false);
        lightSwitch.SetActive(false);
        lightBulbSprite.SetActive(false);
        placeDownStepGameObject.SetActive(false);
        InteractiveSignals.TriggerOnLightTurnedOn();

    }


    private void OnDestroy()
    {
        recenterHudButton.OnRecenterButtonPressed -= OnRecenterButtonPressed;
        flashlightHudButton.OnFlashlightTurnedOff -= OnFlashlightTurnedOff;
        pickableObject.OnObjectPickedUp -= OnObjectPickedUp;
        InteractiveSignals.OnExitCodeMatched -= OnExitCodeMatched;
    }

    private void OnRecenterButtonPressed()
    {
        if (currentStep == 0)
        {
            nextHudPageButton.SetActive(true);
            moveStepGameObject.SetActive(true);
            OnTutorialStepCompleted();
        }
    }
    private void OnFlashlightTurnedOff()
    {
        if (currentStep == 2 && !flashlightHudButton.GetTutorialStepCompleted())
        {
            flashlightHudButton.SetTutorialStepCompleted(true);
            lightController.OnLightTurnedOn();
            pickableObject.gameObject.SetActive(true);
            codePanel.SetActive(true);
            lightSwitch.SetActive(true);
            lightBulbSprite.SetActive(true);

            InteractiveSignals.TriggerOnLightTurnedOn();
            OnTutorialStepCompleted();
        }
    }

    public void OnMoveStepCompleted()
    {
        if (currentStep == 1)
        {
            lightController.OnLightTurnedOff();
            InteractiveSignals.TriggerOnLightTurnedOff();
            moveStepGameObject.SetActive(false);
            OnTutorialStepCompleted();
        }
    }

    private void OnObjectPickedUp()
    {
        if (currentStep == 3)
        {
            placeDownStepGameObject.SetActive(true);
            OnTutorialStepCompleted();
        }
    }

    public void OnObjectPlacedDown()
    {
        if (currentStep == 4)
        {
            OnTutorialStepCompleted();
        }
    }

    private void OnTutorialStepCompleted()
    {
        tutorialStepObjects[currentStep].SetActive(false);
        if (currentStep + 1 < tutorialStepObjects.Length)
        {
            currentStep += 1;
            tutorialStepObjects[currentStep].SetActive(true);
        }
        AudioManager.Instance.PlayCorrectPlaceSpotSound();
    }

    private void OnExitCodeMatched()
    {
        fadeInOutController.PlayFadeInEffect(NextScene.NormalGame);
    }
}
