using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Torch : MonoBehaviour
{
    [SerializeField] Light torchLight;
    [SerializeField] GameObject fireEffect;
    public void TurnOn()
    {
        torchLight.enabled = true;
        fireEffect.SetActive(true);
    }

    public void TurnOff()
    {
        torchLight.enabled = false;
        fireEffect.SetActive(false);
    }
}
