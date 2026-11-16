using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitApplicationButton : Interactable
{
    protected override void Interact()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }


}
