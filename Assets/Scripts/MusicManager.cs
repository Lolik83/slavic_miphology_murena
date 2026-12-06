using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    [Header("Playlist Settings")]
    [SerializeField] private List<AudioClip> playlist = new List<AudioClip>();
    private int currentTrackIndex = 0;

    [SerializeField] private Slider sfxSlider;
    

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
    }

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        audioSource.volume = savedVolume;

        // 2. ≈сли слайдер назначен, настраиваем его
        if (sfxSlider != null)
        {
            sfxSlider.value = savedVolume;
            sfxSlider.onValueChanged.AddListener(SetVolume);
        }

        if (playlist.Count > 0)
        {
            PlayTrack(0);
        }
    }

    private void Update()
    {
        if (!audioSource.isPlaying && playlist.Count > 0)
        {
            NextTrack();
        }
    }

    private void PlayTrack(int index)
    {
        if (index < 0 || index >= playlist.Count) return;

        currentTrackIndex = index;
        audioSource.clip = playlist[currentTrackIndex];
        audioSource.Play();
    }

    public void NextTrack()
    {
        if (playlist.Count == 0) return;

        currentTrackIndex++;

        if (currentTrackIndex >= playlist.Count)
        {
            currentTrackIndex = 0;
        }

        PlayTrack(currentTrackIndex);
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }
    public static void PlayMusic(AudioClip newClip)
    {
        if (instance == null || newClip == null) return;

        // ≈сли этот трек уже играет, не перезапускаем
        if (instance.audioSource.clip == newClip && instance.audioSource.isPlaying) return;

        instance.audioSource.clip = newClip;
        instance.audioSource.Play();
    }
}
