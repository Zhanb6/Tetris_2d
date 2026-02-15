using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject modesPanel;

    // Настройки режимов игры
    private static GameModeManager.GameMode selectedMode = GameModeManager.GameMode.Endless;
    private static int selectedTargetLevel = 10;
    private static int selectedTargetLines = 50;
    private static float selectedTargetTime = 180f;

    private void Start()
    {
        // Ensure only the main menu is visible at start
        ShowMainMenu();
    }

    public void PlayGame()
    {
        // Assumes the game scene is at build index 1, or you can use string name
        // SceneManager.LoadScene("GameSceneName"); 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void OpenSettings()
    {
        menuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        if (modesPanel != null) modesPanel.SetActive(false);
    }

    public void OpenModes()
    {
        menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        modesPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        menuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (modesPanel != null) modesPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    public void ToggleMusic()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMusic();
        }
    }

    public void NextTrack()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.NextTrack();
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
    }

    // === МЕТОДЫ ДЛЯ ВЫБОРА РЕЖИМОВ ИГРЫ ===

    public void SelectEndlessMode()
    {
        selectedMode = GameModeManager.GameMode.Endless;
        Debug.Log("Selected: Endless Mode");
    }

    public void SelectTargetLevelMode(int targetLevel)
    {
        selectedMode = GameModeManager.GameMode.TargetLevel;
        selectedTargetLevel = targetLevel;
        Debug.Log($"Selected: Target Level Mode - Level {targetLevel}");
    }

    public void SelectLineClearMode(int targetLines)
    {
        selectedMode = GameModeManager.GameMode.LineClear;
        selectedTargetLines = targetLines;
        Debug.Log($"Selected: Line Clear Mode - {targetLines} lines");
    }

    public void SelectTimeAttackMode(float timeInSeconds)
    {
        selectedMode = GameModeManager.GameMode.TimeAttack;
        selectedTargetTime = timeInSeconds;
        Debug.Log($"Selected: Time Attack Mode - {timeInSeconds}s");
    }

    public void PlayWithSelectedMode()
    {
        // Сохраняем выбранные параметры в статические переменные
        // которые будут использованы GameModeManager при загрузке сцены
        PlayerPrefs.SetInt("GameMode", (int)selectedMode);
        PlayerPrefs.SetInt("TargetLevel", selectedTargetLevel);
        PlayerPrefs.SetInt("TargetLines", selectedTargetLines);
        PlayerPrefs.SetFloat("TargetTime", selectedTargetTime);
        PlayerPrefs.Save();

        // Загружаем игровую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Вспомогательные методы для кнопок с конкретными значениями
    public void PlayTargetLevel5() { SelectTargetLevelMode(5); PlayWithSelectedMode(); }
    public void PlayTargetLevel10() { SelectTargetLevelMode(10); PlayWithSelectedMode(); }
    public void PlayTargetLevel15() { SelectTargetLevelMode(15); PlayWithSelectedMode(); }
    public void PlayTargetLevel20() { SelectTargetLevelMode(20); PlayWithSelectedMode(); }
    
    public void PlayLineClear25() { SelectLineClearMode(25); PlayWithSelectedMode(); }
    public void PlayLineClear50() { SelectLineClearMode(50); PlayWithSelectedMode(); }
    public void PlayLineClear100() { SelectLineClearMode(100); PlayWithSelectedMode(); }
    
    public void PlayTimeAttack2Min() { SelectTimeAttackMode(120); PlayWithSelectedMode(); }
    public void PlayTimeAttack3Min() { SelectTimeAttackMode(180); PlayWithSelectedMode(); }
    public void PlayTimeAttack5Min() { SelectTimeAttackMode(300); PlayWithSelectedMode(); }
}
