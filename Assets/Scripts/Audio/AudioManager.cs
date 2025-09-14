using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//audio from:
// freesound_community
//

public class AudioManager : MonoBehaviour
{
    [Header("One-Shot Prefab")]
    [SerializeField] private AudioSource source;
    
    [Header("Active Sources")]
    public List<AudioSource> activeSources = new List<AudioSource>();

    private Coroutine _coroutine;
    
    #region Singleton
    //THE SINGLETON EXPERIENCE
    public static AudioManager Instance {get; private set;}
    private void Awake()
    {
        //THERE CAN ONLY BE ONE
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        //set singleton to this
        Instance = this;
        
        //dont destroy when moving scenes
        DontDestroyOnLoad(this);
    }
    #endregion

    #region Play Sounds
    
    public AudioSource PlaySound(AudioClip clip, float volume)
    {
        //instantiate audio
        AudioSource audioSource = Instantiate(source, transform.position, Quaternion.identity, transform);
        
        //set audio source and play
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
        
        //destroy audiosource after clip length
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
        
        return audioSource;
    }

    private AudioSource PlayLoop(AudioClip clip, float volume)
    {
        //instantiate audio
        AudioSource audioSource = Instantiate(source, transform.position, Quaternion.identity, transform);
        
        //set audio source and play
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.Play();
        
        //add to list of activeSources
        activeSources.Add(audioSource);

        return audioSource;
    }

    public void ClearAllAudioSources()
    {
        if (activeSources.Count == 0) return;
        foreach (AudioSource audioSource in activeSources)
        {
            if (audioSource != null)
            {
                audioSource.Stop();
                Destroy(audioSource.gameObject);
            }
        }
        activeSources.Clear();
    }

    public void PlayRandomSound(List<AudioClip> clips, float volume)
    {
        int index = Random.Range(0, clips.Count - 1);
        PlaySound(clips[index], volume);
    }

    public void PlayRandomPitch(AudioClip clip, float volume)
    {
        //instantiate audio
        AudioSource audioSource = Instantiate(source, transform.position, Quaternion.identity);
        
        //set audio source and play
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = Random.Range(0.5f, 0.9f);
        audioSource.Play();
        
        //destroy audiosource after clip length
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }
    
    #endregion

    #region Fade In / Fade Out

    public void FadeOut(AudioSource src, float dur)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(FadeOutCoroutine(src, dur));
    }

    private IEnumerator FadeOutCoroutine(AudioSource src, float dur)
    {
        //set and ensure starting volume is fade worthy
        float startingVolume = src.volume;
        if (startingVolume <= 0f) yield break;
        
        //fade out
        for (float elapsedTime = 0; elapsedTime < dur; elapsedTime += Time.deltaTime)
        {
            src.volume = Mathf.Lerp(startingVolume, 0f, elapsedTime / dur);
            yield return null;
        }

        //ensure final volume
        src.volume = 0f;
        
        //remove if active loop
        if (activeSources.Contains(src))
        {
            activeSources.Remove(src);
            Destroy(src.gameObject);
        }
    }

    public void FadeIn(AudioSource src, float dur, float vol)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(FadeInCoroutine(src, dur, vol));
    }

    private IEnumerator FadeInCoroutine(AudioSource src, float dur, float vol)
    {
        //set and ensure starting volume is fade worthy
        float startingVolume = src.volume;
        if (startingVolume > 0.1f) yield break;
        
        //fade in 
        for (float elapsedTime = 0; elapsedTime < dur; elapsedTime += Time.deltaTime)
        {
            src.volume = Mathf.Lerp(startingVolume, vol, elapsedTime / dur);
            yield return null;
        }
        
        //ensure final volume
        src.volume = vol;
    }
    
    public void FadeAndReplace(AudioSource oldSource, AudioSource newSource, float dur, float vol)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(FadeReplaceCoroutine(oldSource, newSource, dur, vol));
    }

    private IEnumerator FadeReplaceCoroutine(AudioSource oldSource, AudioSource newSource, float dur, float vol)
    {
        float startingVolume = oldSource.volume;

        //fade in and out
        for (float elapsedTime = 0; elapsedTime < dur; elapsedTime += Time.deltaTime)
        {
            oldSource.volume = Mathf.Lerp(startingVolume, 0f, elapsedTime / dur);
            newSource.volume = Mathf.Lerp(0f, vol, elapsedTime / dur);
            yield return null;
        }
        
        //destroy and remove old source
        if (activeSources.Contains(oldSource)) activeSources.Remove(oldSource);
        Destroy(oldSource.gameObject);
        
        //ensure volume is correct and make music source new source
        newSource.volume = vol;
    }
    
    #endregion
}
