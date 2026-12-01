using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MusicPlayer : MonoBehaviour
{
    [Header("UI Elems")]
    [SerializeField]
    private Button backButton;
    [SerializeField]
    private Button pausePlayButton;
    [SerializeField]
    private Button nextButton;
    [SerializeField]
    private Button exitButton;
    [SerializeField]
    private Text textMusicName;
    [SerializeField]
    private Slider sliderVolume;
    [SerializeField]
    private MusicStorage musicStorage;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    private int currentIndex = 0;
    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!musicStorage) return;
        if (musicStorage.Count == 0) return;

        /* Create audio source*/
        if (!audioSource)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        /* Bind events on clicked */
        if (backButton) backButton.onClick.AddListener(OnBackButtonPressed);
        if (pausePlayButton) pausePlayButton.onClick.AddListener(OnPausePlayButtonPressed);
        if (nextButton) nextButton.onClick.AddListener(OnNextButtonPressed);
        if (exitButton) exitButton.onClick.AddListener(OnExitButtonPressed);

        /* Volume setings */
        if (sliderVolume)
        {
            sliderVolume.minValue = 0f;
            sliderVolume.maxValue = 1f;

            sliderVolume.onValueChanged.AddListener(OnVolumeChanged);

            sliderVolume.value = 0.15f;
        }
        PlayTrack(0);
    }

    private void Update()
    {
        if (audioSource && !audioSource.isPlaying && !isPaused && audioSource.clip != null)
        {
            OnNextButtonPressed();
        }
    }

    #region Music
    public void UpdateMusicInfo()
    {
        if (!musicStorage || musicStorage.Count == 0) return;

        var entry = musicStorage.MusicList[currentIndex];
        if (textMusicName) textMusicName.text = entry.name;
    }

    private void PlayTrack(int index)
    {
        if (!musicStorage || musicStorage.Count == 0) return;

        currentIndex = (index + musicStorage.Count) % musicStorage.Count;
        var entry = musicStorage.MusicList[currentIndex];

        if (audioSource.clip == entry.clip && audioSource.isPlaying)
            return;

        audioSource.clip = entry.clip;
        audioSource.Play();
        isPaused = false;

        UpdateMusicInfo();
        UpdatePausePlayButtonText();
    }

    private void UpdatePausePlayButtonText()
    {
        if (!pausePlayButton) return;
        var label = pausePlayButton.GetComponentInChildren<Text>();
        if (label) label.text = isPaused ? "Play" : "Pause";
    }

    public void OnBackButtonPressed()
    {
        PlayTrack(currentIndex - 1);
    }

    public void OnExitButtonPressed()
    {
        Application.Quit();
    }

    public void OnPausePlayButtonPressed()
    {
        if (!audioSource) return;

        if (isPaused)
        {
            audioSource.UnPause();
            isPaused = false;
        }
        else
        {
            audioSource.Pause();
            isPaused = true;
        }
        UpdatePausePlayButtonText();
    }

    public void OnNextButtonPressed()
    {
        PlayTrack(currentIndex + 1);
    }

    private void OnVolumeChanged(float value)
    {
        if (audioSource) audioSource.volume = value;
    }

    private void OnDestroy()
    {
        if (backButton) backButton.onClick.RemoveListener(OnBackButtonPressed);
        if (pausePlayButton) pausePlayButton.onClick.RemoveListener(OnPausePlayButtonPressed);
        if (nextButton) nextButton.onClick.RemoveListener(OnNextButtonPressed);
        if (sliderVolume) sliderVolume.onValueChanged.RemoveListener(OnVolumeChanged);
    }
    #endregion


}
