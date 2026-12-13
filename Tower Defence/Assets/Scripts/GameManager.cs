using UnityEngine;
using UnityEngine.SceneManagement;

// game loop manager for game flow
public class GameManager : MonoBehaviour
{
    public static GameManager instance; // static reference to game manager

    public GameObject pausePanel; // pause screen overlay
    public string menuSceneName = "MainMenu"; // name of main menu scene
    public bool isPaused = false; // current pause state
    public float currentSpeed = 1f; // selected game speed, 1x or 2x

    private float returnHoldTimer = 0f; // seconds the return key has been held

    public bool IsDoubleSpeed
    {
        get { return currentSpeed > 1.5f; }
    }

    // set instance and reset time scale on awake
    void Awake()
    {
        instance = this;
        currentSpeed = 1f;
        Time.timeScale = 1f;
        isPaused = false;
    }

    // initialise pause panel reference and ensure unpaused on start
    void Start()
    {
        currentSpeed = 1f;

        // keep paused until difficulty is confirmed
        if (DifficultySelectionHUD.instance == null || DifficultySelectionHUD.instance.isConfigured)
        {
            ApplyTimeScale();
        }
        else
        {
            Time.timeScale = 0f;
        }

        isPaused = false;

        if (pausePanel == null && HUD.instance != null)
        {
            pausePanel = HUD.instance.pausePanel;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    // handle pause speed and return key input
    void Update()
    {
        if (IsGameEnded())
        {
            HandleReturnHold();

            if (PlayerControls.IsDown(ControlAction.Pause))
            {
                ReturnToMenu();
            }

            return;
        }

        // the difficulty modal owns the pause until the player confirms it
        if (DifficultySelectionHUD.instance != null && !DifficultySelectionHUD.instance.isConfigured)
        {
            return;
        }

        if (PlayerControls.IsDown(ControlAction.Pause))
        {
            TogglePause();
        }

        if (PlayerControls.IsDown(ControlAction.ToggleSpeed))
        {
            ToggleGameSpeed();
        }

        HandleReturnHold();
    }

    // return to the menu only after the bound key has been held long enough
    void HandleReturnHold()
    {
        if (PlayerControls.IsHeld(ControlAction.ReturnToMenu))
        {
            returnHoldTimer += Time.unscaledDeltaTime;

            if (returnHoldTimer >= PlayerControls.HoldToReturnSeconds)
            {
                returnHoldTimer = 0f;

                if (HUD.instance != null)
                {
                    HUD.instance.SetReturnHoldDisplay(0f);
                }

                ReturnToMenu();
                return;
            }

            if (HUD.instance != null)
            {
                HUD.instance.SetReturnHoldDisplay(returnHoldTimer / PlayerControls.HoldToReturnSeconds);
            }
        }
        else if (returnHoldTimer > 0f)
        {
            returnHoldTimer = 0f;

            if (HUD.instance != null)
            {
                HUD.instance.SetReturnHoldDisplay(0f);
            }
        }
    }

    bool IsGameEnded()
    {
        if (HUD.instance == null)
        {
            return false;
        }

        bool lost = HUD.instance.gameOverPanel != null && HUD.instance.gameOverPanel.activeSelf;
        bool won = HUD.instance.victoryPanel != null && HUD.instance.victoryPanel.activeSelf;
        return lost || won;
    }

    // toggle pause state and game speed
    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    // pause game and freeze time
    public void PauseGame()
    {
        isPaused = true;

        if (GridSelector.instance != null)
        {
            GridSelector.instance.CancelPlacement();
            GridSelector.instance.ClearSelection();
        }

        ApplyTimeScale();

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    // resume game and restore the selected speed
    public void ResumeGame()
    {
        isPaused = false;
        ApplyTimeScale();

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    // switch between normal and double game speed
    public void ToggleGameSpeed()
    {
        if (IsDoubleSpeed)
        {
            currentSpeed = 1f;
        }
        else
        {
            currentSpeed = 2f;
        }

        ApplyTimeScale();

        if (HUD.instance != null)
        {
            HUD.instance.RefreshSpeedButton();
        }
    }

    // apply the selected speed unless paused configuring or a cutscene holds the game at zero
    public void ApplyTimeScale()
    {
        if (CutscenePlayer.instance != null && CutscenePlayer.instance.isPlaying)
        {
            return;
        }

        if (DifficultySelectionHUD.instance != null && !DifficultySelectionHUD.instance.isConfigured)
        {
            Time.timeScale = 0f;
            return;
        }

        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = currentSpeed;
        }
    }

    // restart active scene and reset time scale
    public void RestartGame()
    {
        currentSpeed = 1f;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // return to main menu scene and reset time scale
    public void ReturnToMenu()
    {
        currentSpeed = 1f;
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
