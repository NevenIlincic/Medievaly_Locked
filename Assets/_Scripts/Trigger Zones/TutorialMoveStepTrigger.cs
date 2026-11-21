using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMoveStepTrigger : MonoBehaviour
{
    [SerializeField] TutorialController tutorialController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialController.OnMoveStepCompleted();
            gameObject.SetActive(false);
        }
    }
}
