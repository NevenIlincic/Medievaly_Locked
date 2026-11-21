using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialPlaceDownTrigger : MonoBehaviour
{
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private string objectTag;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(objectTag))
        {
            tutorialController.OnObjectPlacedDown();
            gameObject.SetActive(false);
        }
    }
}
