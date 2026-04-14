using UnityEngine;
using System.Collections.Generic;
public class AudioManager : MonoBehaviour
{
    // existing lowercase field (kept for compatibility)
    public static AudioManager instance;

    // Public property with the expected PascalCase name so other scripts
    // referencing AudioManager.Instance will compile and continue to work.
    public static AudioManager Instance => instance;

    private AudioSource systemsource;
    private List<AudioSource> activeSources;

    #region awake
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            systemsource = GetComponent<AudioSource>();
            activeSources = new List<AudioSource>();
        }
        else{
            Destroy(gameObject);
        }
    }
    #endregion awake


    #region audioplayback

    public void play(AudioClip clip)
    {
        systemsource.Stop();
        systemsource.clip = clip;
        systemsource.Play();
    }

    public void playoneshot(AudioClip clip)
    {
        systemsource.PlayOneShot(clip);
    }

    public void stop()
    {
        systemsource.Stop();
    }

    public void pause()
    {
        systemsource.Pause();
    }

    public void resume()
    {
        systemsource.UnPause();
    }
    
    
    #endregion audioplayback
    
    #region audio3d
    
    public void play(AudioClip clip, AudioSource source)
    {
        if (!activeSources.Contains(source))
        {
            activeSources.Add(source);
        }
        systemsource.Stop();
        systemsource.clip = clip;
        systemsource.Play();
    }

   

    public void stop(AudioSource source)
    {
        if (activeSources.Contains(source))
        {
            activeSources.Remove(source);
        }
        source.Stop();
    }

    public void pause(AudioSource source)
    {
        source.Pause();
    }

    public void resume(AudioSource source)
    {
        source.UnPause();
    }
    public void playoneshot(AudioClip clip, AudioSource source)
    {
        source.PlayOneShot(clip);
    }
    #endregion audio3d

    // Compatibility wrappers (PascalCase) so other scripts that follow
    // C# naming conventions can call methods like Play/Stop/Pause/Resume.
    // These simply forward to the existing implementations below.
    public void Play(AudioClip clip) => play(clip);
    public void Play(AudioClip clip, AudioSource source) => play(clip, source);
    public void PlayOneShot(AudioClip clip) => playoneshot(clip);
    public void PlayOneShot(AudioClip clip, AudioSource source) => playoneshot(clip, source);

    public void Stop() => stop();
    public void Stop(AudioSource source) => stop(source);

    public void Pause() => pause();
    public void Pause(AudioSource source) => pause(source);

    public void Resume() => resume();
    public void Resume(AudioSource source) => resume(source);

// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

// Update is called once per frame
    void Update()
    {
    
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is create
}
