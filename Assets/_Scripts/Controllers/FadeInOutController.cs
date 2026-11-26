using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum NextScene
{
    MainMenu,
    NormalGame,
    Tutorial
}
public class FadeInOutController : MonoBehaviour
{
    public event Action OnFadeInEffectCompleted;
    public event Action OnFadeOutEffectCompleted;
    [SerializeField] private string fadeInTriggerName = "Fade_In";
    [SerializeField] private string fadeOutTriggerName = "Fade_Out";
    [SerializeField] private string idleStateTriggerName = "Idle_State";

    private Animator animator;
    private NextScene nextScene = NextScene.NormalGame;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayFadeInEffect(NextScene _nextScene)
    {
        nextScene = _nextScene;
        animator.ResetTrigger(fadeInTriggerName);
        animator.SetTrigger(fadeInTriggerName);
    }

    public void PlayFadeOutEffect()
    {
        animator.ResetTrigger(fadeOutTriggerName);
        animator.SetTrigger(fadeOutTriggerName);
    }

    // Poziva se iz Animation prozora
    public void OnFadeInCompleted()
    {
        OnFadeInEffectCompleted?.Invoke();

        StartCoroutine(ChangeScene(1f));
    }
    public void OnFadeOutCompleted()
    {
        animator.ResetTrigger(idleStateTriggerName);
        animator.SetTrigger(idleStateTriggerName);
    }

    private IEnumerator ChangeScene(float delay)
    {
        yield return new WaitForSeconds(delay);
        switch (nextScene)
        {
            case NextScene.MainMenu:
                SceneManager.LoadScene("Main Menu");
                break;
            case NextScene.NormalGame:
                SceneManager.LoadScene("HelloCardboard");
                break;
            case NextScene.Tutorial:
                SceneManager.LoadScene("Tutorial");
                break;
            default:
                yield break;
        }
    }

}
