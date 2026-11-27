using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExitCodeController : MonoBehaviour
{
    [Header("Bottle Controllers")]
    [SerializeField] private DarkBalloonsController darkBalloonsController;
    [SerializeField] private LightBalloonsController lightBalloonsController;
    [Header("Code Text")]
    [SerializeField] private Sprite[] digitSprites;

    [SerializeField] private int numPickablesForCode = 3;
    [SerializeField] private bool isTutorial = false;

    private int firstCodeNumber;
    private int secondCodeNumber;
    private int thirdCodeNumber;
    private int fourthCodeNumber;
    private int fifthCodeNumber;


    private void Awake()
    {
        if (!isTutorial)
        {
            firstCodeNumber = Random.Range(0, 10);
            secondCodeNumber = Random.Range(0, 10);
            thirdCodeNumber = Random.Range(0, 10);
            fourthCodeNumber = Random.Range(0, 10);
            fifthCodeNumber = Random.Range(0, 10);
        }
        else
        {
            firstCodeNumber = 2;
            secondCodeNumber = 9;
            thirdCodeNumber = 5;
            fourthCodeNumber = 8;
            fifthCodeNumber = 2;
        }
    }
    private void Start()
    {
        //pickableObjectsCode.SetActive(false);
        Debug.Log($"{firstCodeNumber}-{secondCodeNumber}-{thirdCodeNumber}-{fourthCodeNumber}-{fifthCodeNumber}");

        if (!isTutorial)
        {
            darkBalloonsController.DestroyUnnecessaryBottles(firstCodeNumber);
            lightBalloonsController.DestroyUnnecessaryBottles(secondCodeNumber);
        }
    }
   

    public int[] GetCodeNumbers()
    {
        int[] codeNumbers = new int[5] { firstCodeNumber, secondCodeNumber, thirdCodeNumber, fourthCodeNumber, fifthCodeNumber };
        return codeNumbers;
    }

    public Sprite GetDigitSpriteOfValue(int digit)
    {
        return digitSprites[digit];
    }
    public Sprite GetDigitSprite(int codeNumberIndex) 
    {
        int digitValue = 0;
        switch (codeNumberIndex)
        {
            case 0:
                digitValue = firstCodeNumber;
                break;
            case 1:
                digitValue = secondCodeNumber;
                break;
            case 2:
                digitValue = thirdCodeNumber;
                break;
            case 3:
                digitValue = fourthCodeNumber;
                break;
            case 4:
                digitValue = fifthCodeNumber;
                break;
            default:
                return null;
        }
        return digitSprites[digitValue];
    }

}
