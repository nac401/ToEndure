using System;
using System.Collections.Generic;
using UnityEngine;

public class TypingAudio : MonoBehaviour
{
    [SerializeField] private List<AudioClip> clips;
    [SerializeField] private float volume;
    
    void Update()
    {
        //did not input anything
        if (Input.anyKeyDown)
        {
            if (Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)) return;
            AudioManager.Instance.PlayRandomSound(clips, volume);
        }
    }
}
