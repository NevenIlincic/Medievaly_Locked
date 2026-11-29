/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : PersistentSingleton<AudioManager>
{
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource effectsAudioSource;

    [SerializeField] private AudioSource minecartAudioSource;

    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip pickUpPutDownSound;
    [SerializeField] private AudioClip switchSound;
    [SerializeField] private AudioClip buttonHoverSound;
    [SerializeField] private AudioClip flashlightSound;
    [SerializeField] private AudioClip correctPlaceSpotSound;
    [SerializeField] private AudioClip wrongCodeButton;
    [SerializeField] private AudioClip hudInteractSound;
    //Effects
    
    public bool isEffectsAudioSourcePlaying()
    {
        return effectsAudioSource.isPlaying;
    }
    public void PlaySound(AudioClip audioClip)
    {
        effectsAudioSource.PlayOneShot(audioClip);
    }

    public void PlaySound(AudioClip audioClip, float volume)
    {
        effectsAudioSource.PlayOneShot(audioClip, volume);
    }

    public void PlayStopMinecartSound(bool shouldPlay)
    {
        if (shouldPlay)
        {
            minecartAudioSource.Play();
        }
        else
        {
            minecartAudioSource.Stop();
        }
    }
    public void PlayWalkSound()
    {
        effectsAudioSource.pitch = Random.Range(0.8f, 1.2f);
        PlaySound(walkSound);
    }
    public void PlayPickUpPutDownSound()
    {
        effectsAudioSource.pitch = Random.Range(0.9f, 1.1f);
        PlaySound(pickUpPutDownSound);
    }
    public void PlaySwitchSound()
    {
        effectsAudioSource.pitch = Random.Range(0.9f, 1.1f);
        PlaySound(switchSound);
    }
    public void PlayButtonHoverSound()
    {
        effectsAudioSource.pitch = Random.Range(0.9f, 1.1f);
        PlaySound(buttonHoverSound);
    }
    public void PlayFlashlightSound()
    {
        PlaySound(flashlightSound);
    }
    public void PlayCorrectPlaceSpotSound()
    {
        PlaySound(correctPlaceSpotSound);
    }
    public void PlayWrongCodeButton()
    {
        PlaySound(wrongCodeButton);
    }
    public void PlayHudInteractSound()
    {
        PlaySound(hudInteractSound);
    }

    public void PlayRandomSound(AudioClip[] audioClips)
    {
        int randomAudioClipIndex = Random.Range(0, audioClips.Length);
        AudioClip audioClip = audioClips[randomAudioClipIndex];
        effectsAudioSource.PlayOneShot(audioClip);
    }

    public void PlayRandomSound(AudioClip[] audioClips, float volume)
    {
        int randomAudioClipIndex = Random.Range(0, audioClips.Length);
        AudioClip audioClip = audioClips[randomAudioClipIndex];
        effectsAudioSource.PlayOneShot(audioClip, volume);
    }

    public void PlayMusic(AudioClip audioClip, float volume)
    {
        if (musicAudioSource.clip == audioClip)
            return;

        musicAudioSource.Stop();
        musicAudioSource.clip = audioClip;
        musicAudioSource.volume = volume;
        musicAudioSource.Play();
    }

    public void PauseMusic()
    {
        musicAudioSource.Pause();
    }

    public void StopMusic()
    {
        musicAudioSource.Stop();
    }

    public void ToggleMusic()
    {
        musicAudioSource.mute = !musicAudioSource.mute;
    }

    public void ToggleEffects()
    {
        effectsAudioSource.mute = !effectsAudioSource.mute;
    }

    public void ChangeMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void ChangeMusicVolume(float volume)
    {
        musicAudioSource.volume = volume;
    }

    public void ChangeEffectsVolume(float volume)
    {
        effectsAudioSource.volume = volume;
    }

    public float CalculateVolumeByCollisionForce(float collisionForce, float forceThreshold)
    {
        float volume = 1;

        if (collisionForce <= forceThreshold)
        {
            volume = collisionForce / forceThreshold;
        }

        Debug.Log("Volume: " + volume);

        return volume;
    }
}
