using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public GameObject pausePanel;

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void TogglePause()
    {
        if (pausePanel == null) return;

        if (pausePanel.activeSelf)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f; // Ensure time is running
        SceneManager.LoadScene(0);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Ensure time is running
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; // Stop time
        
        // Mute music optionally
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(0.2f);
    }

    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; // Resume time
        
        // Restore volume
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(0.5f);
    }

    // Методы для UI кнопок в меню паузы
    public void ToggleMusic()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.ToggleMusic();
    }

    public void NextTrack()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.NextTrack();
    }

    public void SetMusicVolume(float volume)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(volume);
    }
}
