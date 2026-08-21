using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool _isPaused;

    //[SerializeField] private InputManager inputManager;

    private InputSystem_Actions input;

    private void Awake()
    {
        pausePanel.SetActive(false);

        input = InputManager.Instance.Actions;

        input.UI.Pause.performed += ctx => TogglePause();
    }

    private void TogglePause()
    {
        if (_isPaused)
        { Debug.Log("Paused"); Resume(); }
        else
        {
            Debug.Log("UNPaused");
            Pause();
        }
    }

    public void Pause()
    {
        _isPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        input.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        _isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        input.Player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }
}