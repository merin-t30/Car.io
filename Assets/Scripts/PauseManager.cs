using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject PauseButton;
    private bool isPaused = false;
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            // Pause the Game and show the UI 
            PauseButton.SetActive(false);
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            // Resume the Game and hide the UI
            PauseButton.SetActive(true);
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
    public void GoToMainMenu()
    {
        // First, ensure the game time is running before loading a scene
        Time.timeScale = 1f;

        // This relies on your "MainMenu" scene being added to Build Settings
        SceneManager.LoadScene("MainMenu");
    }

    // Update is called once per frame
    public void SetPauseButtonActive(bool isActive)
    {
        // The button should only be enabled if it exists and the game isn't paused
        // Note: If you use Time.timeScale=0 for Game Over, you must manually 
        // disable the button here, as the normal Update/TogglePause won't run.
        PauseButton.SetActive(isActive);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

    }
}
