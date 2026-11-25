using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialHudButton : Interactable
{
    protected override void BeforeInteract()
    {
        
    }
    protected override void Interact()
    {
        SceneManager.LoadScene("Tutorial");
    }
}
