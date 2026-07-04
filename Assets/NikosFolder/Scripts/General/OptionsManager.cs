using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public static OptionsManager Instance;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [SerializeField] private Slider turnTimeSlider;
    [SerializeField] private TextMeshProUGUI turnTimeText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        turnTimeSlider.value = PlayerPrefs.GetFloat("HeroTurnTime", 30);

        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);
        SetTurnTime(turnTimeSlider.value);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        turnTimeSlider.onValueChanged.AddListener(SetTurnTime);
    }

    

    private void SetMusicVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    private void SetSFXVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(volume);
        }
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private void SetTurnTime(float time)
    {
        int cleanTime = Mathf.RoundToInt(time);
        if (turnTimeText != null)
        {
            turnTimeText.text = cleanTime.ToString() + "s";
        }
        PlayerPrefs.SetFloat("HeroTurnTime", cleanTime);
    }

    public static float GetHeroTurnTime()
    {

        return PlayerPrefs.GetFloat("HeroTurnTime", 30);
      
    }
}
