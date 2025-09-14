using System.Collections.Generic;
using UnityEngine;

public class ErrorAudio : MonoBehaviour
{
    [SerializeField] private List<AudioClip> errorClips;
    [SerializeField] private float volume;
    
    public void Play()
    {
        AudioManager.Instance.PlayRandomSound(errorClips, volume);
    }
}
