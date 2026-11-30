using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SettingsController : MonoBehaviour
{

    [Header("HUD Activation Angle")]
    [SerializeField] private TextMeshPro hudActivationAngle;
    [SerializeField] private HudActivationAngleButton hudActivationAngleButton1;
    [SerializeField] private HudActivationAngleButton hudActivationAngleButton2;
    [SerializeField] private float hudActivationAngleValue = 45f;
    [SerializeField] private float MinAngle = 20f;
    [SerializeField] private float MaxAngle = 70f;

    [Header("Gaze Time")]
    [SerializeField] private TextMeshPro gazeTime;
    [SerializeField] private SettingsGazeTimeButton settingsGazeTimeButton1;
    [SerializeField] private SettingsGazeTimeButton settingsGazeTimeButton2;
    [SerializeField] private float gazeTimeLimitValue = 2f;
    [SerializeField] private float MinGazeTime = 0.5f;
    [SerializeField] private float MaxGazeTime = 3f;

    [Header("HUD Height")]
    [SerializeField] private TextMeshPro hudHeight;
    [SerializeField] private SettingsHudHeightButton settingsHudHeightButton1;
    [SerializeField] private SettingsHudHeightButton settingsHudHeightButton2;
    [SerializeField] private float hudHeightValue = 1.2f;
    [SerializeField] private float MinHudHeight = 0.5f;
    [SerializeField] private float MaxHudHeight = 3f;


    private void Start()
    {
        hudActivationAngleButton1.OnAngleChanged += OnHudActivationAngleChanged;
        hudActivationAngleButton2.OnAngleChanged += OnHudActivationAngleChanged;

        settingsGazeTimeButton1.OnGazeTimeChanged += OnGazeTimeChanged;
        settingsGazeTimeButton2.OnGazeTimeChanged += OnGazeTimeChanged;

        settingsHudHeightButton1.OnHudHeightChanged += OnHudHeightChanged;
        settingsHudHeightButton2.OnHudHeightChanged += OnHudHeightChanged;

        hudActivationAngle.text = $"{hudActivationAngleValue}";
        gazeTime.text = $"{gazeTimeLimitValue:F1}s";
        hudHeight.text = $"{hudHeightValue:F1}";
    }
    private void OnDestroy()
    {
        hudActivationAngleButton1.OnAngleChanged -= OnHudActivationAngleChanged;
        hudActivationAngleButton2.OnAngleChanged -= OnHudActivationAngleChanged;

        settingsGazeTimeButton1.OnGazeTimeChanged -= OnGazeTimeChanged;
        settingsGazeTimeButton2.OnGazeTimeChanged -= OnGazeTimeChanged;

        settingsHudHeightButton1.OnHudHeightChanged -= OnHudHeightChanged;
        settingsHudHeightButton2.OnHudHeightChanged -= OnHudHeightChanged;
    }


    private void OnHudActivationAngleChanged(float angleStep)
    {
        hudActivationAngleValue += angleStep;
        if (hudActivationAngleValue < MinAngle)
        {
            hudActivationAngleValue = MinAngle;
        }
        else if (hudActivationAngleValue > MaxAngle)
        {
            hudActivationAngleValue = MaxAngle;
        }
        hudActivationAngle.text = $"{hudActivationAngleValue:F1}";

    }

    private void OnGazeTimeChanged(float timeStep)
    {
        gazeTimeLimitValue += timeStep;
        if (gazeTimeLimitValue < MinGazeTime)
        {
            gazeTimeLimitValue = MinGazeTime;
        }
        else if (gazeTimeLimitValue > MaxGazeTime)
        {
            gazeTimeLimitValue = MaxGazeTime;
        }
        gazeTime.text = $"{gazeTimeLimitValue:F1}s";
    }
    private void OnHudHeightChanged(float heightStep)
    {
        hudHeightValue += heightStep;
        if (hudHeightValue < MinHudHeight)
        {
            hudHeightValue = MinHudHeight;
        }
        else if (hudHeightValue > MaxHudHeight)
        {
            hudHeightValue = MaxHudHeight;
        }
        hudHeight.text = $"{hudHeightValue:F1}";
    }

    public float GetHudActivationAngleValue()
    {
        return hudActivationAngleValue;
    }

    public float GetGazeTimeLimitValue()
    {
        return gazeTimeLimitValue;
    }

    public float GetHudHeightValue()
    {
        return hudHeightValue;
    }
   

}
