using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClick;


    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float savedSFXVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        SetMusicVolume(savedMusicVol);
        SetSFXVolume(savedSFXVol);
    }


    //Plays background music. Replaces any currently playing.
    public void PlayMusic(AudioClip clip)
    {
        if(clip == null) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    //Plays a sound effect. Can be played over other sound effects.
    public void PlaySFX(AudioClip clip)
    {
        if(clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    //Control music volume
    public void SetMusicVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

    //Control SFX volume  
    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = Mathf.Clamp01(volume);
    }

    //Plays the sound effect for ui click
    public void PlayUIClick()
    {
        if (buttonClick != null) PlaySFX(buttonClick);
    }
}

