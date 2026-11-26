using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] private FadeInOutController fadeInOutController;


    private void Start()
    {
        fadeInOutController.PlayFadeOutEffect();
    }
}
