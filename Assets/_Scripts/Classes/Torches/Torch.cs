using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Torch : MonoBehaviour
{
    [SerializeField] Light torchLight;

    public void TurnOn()
    {
        torchLight.enabled = true;
    }

    public void TurnOff()
    {
        torchLight.enabled = false;
    }
}
