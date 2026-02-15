using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxSource;      // Для эффектов (шаг, поворот, очистка)
    public AudioSource musicSource;    // Для фоновой музыки

    [Header("Sound Clips")]
    public AudioClip moveSound;
    public AudioClip rotateSound;
    public AudioClip dropSound;
    public AudioClip clearLineSound;
    public AudioClip gameOverSound;

    [Header("Music Tracks")]
    public AudioClip[] musicTracks;
    private int currentTrackIndex = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Звук не должен прерываться при смене сцен
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Запускаем первую песню при старте, если она есть
        if (musicSource != null && musicTracks != null && musicTracks.Length > 0)
        {
            PlayMusic(0);
        }
    }

    public void PlayMusic(int trackIndex)
    {
        if (musicSource == null || musicTracks == null || musicTracks.Length == 0) return;

        if (trackIndex >= 0 && trackIndex < musicTracks.Length)
        {
            currentTrackIndex = trackIndex;
            musicSource.clip = musicTracks[currentTrackIndex];
            musicSource.Play();
        }
    }

    public void NextTrack()
    {
        if (musicTracks == null || musicTracks.Length == 0) return;
        
        currentTrackIndex = (currentTrackIndex + 1) % musicTracks.Length;
        PlayMusic(currentTrackIndex);
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void ToggleMusic()
    {
        if (musicSource == null) return;

        if (musicSource.isPlaying)
            musicSource.Pause();
        else
            musicSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null) musicSource.volume = volume;
    }

    public void PlayMove()
    {
        PlaySFX(moveSound);
    }

    public void PlayRotate()
    {
        PlaySFX(rotateSound);
    }

    public void PlayDrop()
    {
        PlaySFX(dropSound);
    }

    public void PlayClearLine()
    {
        PlaySFX(clearLineSound);
    }

    public void PlayGameOver()
    {
        if (musicSource != null && musicSource.isPlaying) musicSource.Stop();
        PlaySFX(gameOverSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
