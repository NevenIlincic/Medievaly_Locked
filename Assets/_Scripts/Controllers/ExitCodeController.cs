using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class ExitCodeController : MonoBehaviour
{
    [Header("Code Text")]
    [SerializeField] private Sprite[] digitSprites;

    [SerializeField] private int numPickablesForCode = 3;

    private int firstCodeNumber;
    private int secondCodeNumber;
    private int thirdCodeNumber;
    private int fourthCodeNumber;
    private int fifthCodeNumber;

    private int pickablesOnRightSpot = 0;

    private void Awake()
    {
        InteractiveSignals.OnPickablePutOnRightSpot += OnObjectPutOnRightSpot;

        firstCodeNumber = Random.Range(0, 10); 
        secondCodeNumber = Random.Range(0, 10);
        thirdCodeNumber = Random.Range(0, 10);
        fourthCodeNumber = Random.Range(0, 10);
        fifthCodeNumber = Random.Range(0, 10);
    }
    private void Start()
    {
        //pickableObjectsCode.SetActive(false);
    }
    private void OnDestroy()
    {
        InteractiveSignals.OnPickablePutOnRightSpot -= OnObjectPutOnRightSpot;
    }

    private void OnObjectPutOnRightSpot()
    {
    }

    public int[] GetCodeNumbers()
    {
        int[] codeNumbers = new int[5] { firstCodeNumber, secondCodeNumber, thirdCodeNumber, fourthCodeNumber, fifthCodeNumber };
        return codeNumbers;
    }


    public Sprite GetDigitSprite(int codeNumberIndex) 
    {
        int digitValue = 0;
        switch (codeNumberIndex)
        {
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
