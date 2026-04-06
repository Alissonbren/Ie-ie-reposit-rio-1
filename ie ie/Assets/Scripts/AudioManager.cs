using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private AudioSource systemSource;
    private List<AudioSource> activeSources;
    
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            systemSource = GetComponent<AudioSource>();
            activeSources = new List<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Play(AudioClip clip)
    {
        systemSource.Stop();
        systemSource.clip = clip;
        systemSource.Play();
    }

    public void PlayOneShot(AudioClip clip)
    {
        systemSource.PlayOneShot(clip);
    }

    public void Pause()
    {
        systemsource.Pause();
    }

    public void Resume()
    {
        systemsource.UnPause();
    }

    void Start()
    {

    }

// Update is called once per frame
    void Update()
    {

    }
}

