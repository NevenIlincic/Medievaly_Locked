using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using UnityEditor.IMGUI.Controls;
using UnityEngine;

public class HUDButtonsController : MonoBehaviour
{
    private bool isGamePaused = false;
    [SerializeField] private GameObject playerCamera;
    
    [Header("HUD Buttons Info")]
    [SerializeField] private List<GameObject> HudButtonsPage0;
    [SerializeField] private List<GameObject> HudButtonsPage1;
    [SerializeField] private List<GameObject> pausedGameHudButtons;
    [SerializeField] private List<GameObject> trainHudButtons;
    [SerializeField] private ExitToMainMenuButton exitToMainMenuButton;

    private List<List<GameObject>> hudPages = new List<List<GameObject>>();
    [SerializeField] private int currentPageIndex = 1;

    [Header("Circular layout info")]
    [SerializeField] private float radius = 0.6f;     //Udaljenost dugmadi od centra igraca
    private float arcAngle = 120f;  //Ugao rasporedjivanja dugmadi
    private float angleOffset = 15f;

    [SerializeField] private bool isTutorial = false;
    //Scripts
    [SerializeField] private SettingsController settingsController;
    [SerializeField] private PauseGameHudButton pauseGameHudButtonScript;
    private CameraController cameraController;
    //private void OnEnable()
    //{
    //    InteractiveSignals.OnRailwayButtonPressed += ChangeToTrainHud;
    //}
    //private void OnDisable()
    //{
    //    InteractiveSignals.OnRailwayButtonPressed -= ChangeToTrainHud;
    //}

    //private void Awake()
    //{
    //    //activePageIndex = currentPageIndex;
    //    //cameraController = playerCamera.GetComponent<CameraController>();
    //    //hudPages.Add(HudButtonsPage0);
    //    //hudPages.Add(HudButtonsPage1);

    //   // hudPages.Add(trainHudButtons);
    //}
    private void Start()
    {
        exitToMainMenuButton.OnExitToMainMenuButtonPressed += OnMainMenuButtonPressed;
        InteractiveSignals.OnPauseStateChanged += OnPauseGameChanged;


        cameraController = playerCamera.GetComponent<CameraController>();
        hudPages.Add(HudButtonsPage0);
        hudPages.Add(HudButtonsPage1);

        arcAngle = hudPages[currentPageIndex].Count * angleOffset;
        ActivateCurrentPageButtons(hudPages[currentPageIndex]);
        if (isTutorial)
        {
            GameObject nextPageHudButton = HudButtonsPage0[HudButtonsPage0.Count - 1];
            nextPageHudButton.SetActive(false);
        }
        ArrangeButtonsInArc(currentPageIndex);
    }

    private void OnDestroy()
    {
        exitToMainMenuButton.OnExitToMainMenuButtonPressed -= OnMainMenuButtonPressed;
        InteractiveSignals.OnPauseStateChanged -= OnPauseGameChanged;
    }
    private void OnValidate()
    {
        //if (HudButtons != null && HudButtons.Count > 0)
        //{
        //    ArrangeButtonsInArc();
        //}

        //if (hudPages[currentPageIndex] != null && hudPages.Count > 0)
        //{
        //    ArrangeButtonsInArc();
        //}
    }

    public void ArrangeButtonsInArc(int pageIndex)
    {
        List<GameObject> currentHudPage = hudPages[pageIndex];
        int count = currentHudPage.Count;
        if (count == 0) return;

        float startAngle = (count == 1) ? 0f : -arcAngle / 2f;
        float angleStep = (count > 1) ? arcAngle / (count - 1) : 0f;

        for (int i = 0; i < count; i++)
        {
            if (currentHudPage[i] == null) continue;

            float currentAngle = startAngle + (angleStep * i);
            float rad = currentAngle * Mathf.Deg2Rad;

            float x = Mathf.Sin(rad) * radius;
            float z = Mathf.Cos(rad) * radius;

            currentHudPage[i].transform.localPosition = new Vector3(x, 0f, z);
        }
    }


    private void LateUpdate()
    {
        if (playerCamera == null || isGamePaused) return;

        //Pozicija HUD-a
        float positionY = settingsController.GetHudHeightValue();
        Vector3 hudPosition = new Vector3(playerCamera.transform.position.x, positionY, playerCamera.transform.position.z);
        transform.position = hudPosition;

        //Rotacija HUD-a
        float headPitch = cameraController.GetHeadPitch();
        if (headPitch < settingsController.GetHudActivationAngleValue())
        {
            float playerY = playerCamera.transform.eulerAngles.y;
            Vector3 currentEulerRotation = transform.eulerAngles;
            transform.rotation = Quaternion.Euler(currentEulerRotation.x, playerY, currentEulerRotation.z);
        }

        //Svako dugme HUD-a se rotira ka kameri (bilboard)
        foreach (GameObject button in hudPages[currentPageIndex])
        {
            if (button == null) continue;

            Vector3 directionAwayFromCamera = button.transform.position - playerCamera.transform.position;
            button.transform.rotation = Quaternion.LookRotation(directionAwayFromCamera, Vector3.up);
        }
    }

    public void DeactivateCurrentHudButtons()
    {
        DeactivateHudPageButtons(hudPages[currentPageIndex]);
    }
    public void ActivateCurrentHudButtons()
    {
        ActivateCurrentPageButtons(hudPages[currentPageIndex]);
    }

    private void DeactivateHudPageButtons(List<GameObject> hudButtonsPage)
    {
        foreach (GameObject hudButton in hudButtonsPage)
        {
            Interactable.DisableInteractable(hudButton);
        }
    }
    private void ActivateCurrentPageButtons(List<GameObject> hudButtonsPage)
    { 
        foreach (GameObject hudButton in hudButtonsPage)
        {
            Interactable.EnableInteractable(hudButton);
        }
    }

    public void ChangeHudToNextPage()
    {
        DeactivateHudPageButtons(hudPages[currentPageIndex]);
        currentPageIndex += 1;
        //activePageIndex = currentPageIndex;
        arcAngle = hudPages[currentPageIndex].Count * angleOffset;
        ActivateCurrentPageButtons(hudPages[currentPageIndex]);
        ArrangeButtonsInArc(currentPageIndex);
    }
    public void ChangeHudToPreviousPage()
    {
        DeactivateHudPageButtons(hudPages[currentPageIndex]);
        currentPageIndex -= 1;
        //activePageIndex = currentPageIndex;
        arcAngle = hudPages[currentPageIndex].Count * angleOffset;
        ActivateCurrentPageButtons(hudPages[currentPageIndex]);
        ArrangeButtonsInArc(currentPageIndex);
    }


    private void ChangeToTrainHud()
    {
        int trainHudPageIndex = 2;
        DeactivateHudPageButtons(hudPages[currentPageIndex]);
        ActivateCurrentPageButtons(hudPages[trainHudPageIndex]);
        ArrangeButtonsInArc(trainHudPageIndex);
    }

    private void OnMainMenuButtonPressed()
    {
        DeactivateCurrentHudButtons();
    }

    private void OnPauseGameChanged(bool isPaused)
    {
        isGamePaused = isPaused;
        if (isPaused)
        {
            DeactivateCurrentHudButtons();
            ActivateCurrentPageButtons(pausedGameHudButtons);
        }
        else
        {
            DeactivateHudPageButtons(pausedGameHudButtons);
            ActivateCurrentHudButtons();
        }
    }
}