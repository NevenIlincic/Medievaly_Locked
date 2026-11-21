using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.LookDev;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private GameObject[] tutorialStepObjects;
    [SerializeField] private Light pointLight;

    [SerializeField] private GameObject nextHudPageButton;
    [SerializeField] private RecenterHudButton recenterHudButton;
    [SerializeField] private GameObject moveStepGameObject;
    [SerializeField] private FlashlightButton flashlightHudButton;
    [Header("Flashlight Step")]
    [SerializeField] private GameObject darkBalloonsHolder;
    [SerializeField] private GameObject lightBalloonsHolder;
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
            pointLight.enabled = true;
            pickableObject.gameObject.SetActive(true);
            codePanel.SetActive(true);
            lightSwitch.SetActive(true);

            InteractiveSignals.TriggerOnLightTurnedOn();
            OnTutorialStepCompleted();
        }
    }

    public void OnMoveStepCompleted()
    {
        if (currentStep == 1)
        {
            pointLight.enabled = false;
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
    }

    private void OnExitCodeMatched()
    {
        SceneManager.LoadScene(0);
    }
}
