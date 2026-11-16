using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HUDButtonsController : MonoBehaviour
{
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private List<GameObject> HudButtons;

    [Header("Praćenje igrača")]
    [SerializeField] private float hudResetPitchTreshold = 20.0f;
    [SerializeField] private float positionY = 0.0f;

    [Header("Kružni raspored (180°)")]
    [SerializeField] private float radius = 0.6f;     // Udaljenost dugmića od centra igrača
    [SerializeField] private float arcAngle = 180f;   // Ugao luka (180 za polukrug)

    private CameraController cameraController;

    private void Awake()
    {
        cameraController = playerCamera.GetComponent<CameraController>();
    }

    private void Start()
    {
        ArrangeButtonsInArc();
    }

    private void OnValidate()
    {
        if (HudButtons != null && HudButtons.Count > 0)
        {
            ArrangeButtonsInArc();
        }
    }

    public void ArrangeButtonsInArc()
    {
        int count = HudButtons.Count;
        if (count == 0) return;

        float startAngle = (count == 1) ? 0f : -arcAngle / 2f;
        float angleStep = (count > 1) ? arcAngle / (count - 1) : 0f;

        for (int i = 0; i < count; i++)
        {
            if (HudButtons[i] == null) continue;

            float currentAngle = startAngle + (angleStep * i);
            float rad = currentAngle * Mathf.Deg2Rad;

            float x = Mathf.Sin(rad) * radius;
            float z = Mathf.Cos(rad) * radius;

            HudButtons[i].transform.localPosition = new Vector3(x, 0f, z);
        }
    }


    private void LateUpdate()
    {
        if (playerCamera == null) return;

        //Pozicija HUD-a
        Vector3 hudPosition = new Vector3(playerCamera.transform.position.x, positionY, playerCamera.transform.position.z);
        transform.position = hudPosition;

        //Rotacija HUD-a
        float headPitch = cameraController.GetHeadPitch();
       
            Debug.Log(headPitch);
        if (headPitch < hudResetPitchTreshold)
        {
            float playerY = playerCamera.transform.eulerAngles.y;
            Vector3 currentEulerRotation = transform.eulerAngles;
            transform.rotation = Quaternion.Euler(currentEulerRotation.x, playerY, currentEulerRotation.z);
        }

        //Svako dugme HUD-a se rotira ka kameri
        foreach (GameObject button in HudButtons)
        {
            if (button == null) continue;

            Vector3 directionAwayFromCamera = button.transform.position - playerCamera.transform.position;
            button.transform.rotation = Quaternion.LookRotation(directionAwayFromCamera, Vector3.up);
        }
    }

}