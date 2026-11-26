using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Torch : MonoBehaviour
{
    [SerializeField] Light torchLight;
    [SerializeField] GameObject fireEffect;
    public void TurnOn()
    {
        if (torchLight != null)
        {
            torchLight.enabled = true;
        }
        if (fireEffect != null)
        {
            fireEffect.SetActive(true);
        }
    }

    public void TurnOff()
    {
        if (torchLight != null)
        {
            torchLight.enabled = false;
        }
        if (fireEffect != null)
        {
            fireEffect.SetActive(false);
        }
    }
}
