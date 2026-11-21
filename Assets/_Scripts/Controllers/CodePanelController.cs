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

    ///SAMO ZA DEBAGOVANJE - OBRISATI !!!!
    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.L))
        //{
        //    OnPanelCodeButtonPressed(Random.Range(0, 10));
        //}
        //if (Input.GetKeyDown(KeyCode.K))
        //{
        //    OnPanelCodeButtonPressed(-1);
        //}
        //if(Input.GetKeyDown(KeyCode.J))
        //{
        //    OnPanelCodeButtonPressed(10);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha0))
        //{
        //    OnPanelCodeButtonPressed(0);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    OnPanelCodeButtonPressed(1);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha2))
        //{
        //    OnPanelCodeButtonPressed(2);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha3))
        //{
        //    OnPanelCodeButtonPressed(3);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha4))
        //{
        //    OnPanelCodeButtonPressed(4);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha5))
        //{
        //    OnPanelCodeButtonPressed(5);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha6))
        //{
        //    OnPanelCodeButtonPressed(6);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha7))
        //{
        //    OnPanelCodeButtonPressed(7);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha8))
        //{
        //    OnPanelCodeButtonPressed(8);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha9))
        //{
        //    OnPanelCodeButtonPressed(9);
        //}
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
            return; 
        }

        int[] actualCode = exitCodeController.GetCodeNumbers();

        for (int i = 0; i < panelDigits.Length; i++)
        {
            if (enteredDigitsList[i] != actualCode[i])
            {
                return;
            }
        }
        InteractiveSignals.TriggerOnExitCodeMatched();
    }
}
