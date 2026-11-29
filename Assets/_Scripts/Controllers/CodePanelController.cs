using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CodePanelController : MonoBehaviour
{
    [SerializeField] private ExitCodeController exitCodeController;

    [SerializeField] private GameObject[] panelDigits;

    private List<SpriteRenderer> panelDigitsRenderers;

    private int enteredDigits = 0;
    private List<int> enteredDigitsList = new List<int>();

    private void Awake()
    {
        InteractiveSignals.OnPanelCodeButtonPressed += OnPanelCodeButtonPressed;
    }
    private void Start()
    {
        int i = 0;
        panelDigitsRenderers = new List<SpriteRenderer>();
        foreach (GameObject panelDigit in panelDigits)
        {
            SpriteRenderer renderer = panelDigit.GetComponent<SpriteRenderer>();
            renderer.enabled = false;
            panelDigitsRenderers.Add(renderer);
            i += 1;
        }
    }

    private void OnDestroy()
    {
        InteractiveSignals.OnPanelCodeButtonPressed -= OnPanelCodeButtonPressed;
    }

    private void OnPanelCodeButtonPressed(int digit)
    {
        //RESET
        if (digit == -1)
        {
            ResetPanel();
            return;
        }
        //SUBMIT
        if (digit == 10)
        {
            CheckIsCodeMatching();
            return;
        }
        if (digit >= 0 && digit <= 9)
        {
            if (enteredDigits < panelDigits.Length)
            {
                panelDigitsRenderers[enteredDigits].sprite = exitCodeController.GetDigitSpriteOfValue(digit);
                panelDigitsRenderers[enteredDigits].enabled = true;
                enteredDigitsList.Add(digit);
                enteredDigits += 1;
            }
        }

    }


    private void ResetPanel()
    {
        foreach (SpriteRenderer renderer in panelDigitsRenderers)
        {
            renderer.enabled = false;
            enteredDigits = 0;
            enteredDigitsList.Clear();
        }
    }

    private void CheckIsCodeMatching()
    {
        if (enteredDigitsList.Count != panelDigits.Length) {
            AudioManager.Instance.PlayWrongCodeButton();
            return; 
        }

        int[] actualCode = exitCodeController.GetCodeNumbers();

        for (int i = 0; i < panelDigits.Length; i++)
        {
            if (enteredDigitsList[i] != actualCode[i])
            {
                AudioManager.Instance.PlayWrongCodeButton();
                return;
            }
        }
        AudioManager.Instance.PlayCorrectPlaceSpotSound();
        InteractiveSignals.TriggerOnExitCodeMatched();
    }
}
