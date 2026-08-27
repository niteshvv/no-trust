using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Level1Intro openingNarration;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject pauseMenu;

    private StarterAssets_input inputActions;

    private bool isGamePaused = false;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private ButterflyManager butterflyManager;

    void Awake() {
        inputActions = new StarterAssets_input();
    }

    void OnEnable() {
        inputActions.Enable();
    }

    void OnDisable() {
        inputActions.Disable();
    }

    void Start() {
        playerController = player.GetComponent<FirstPersonController>();
        butterflyManager = FindAnyObjectByType<ButterflyManager>();
        pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (inputActions.Player.Pause.WasPressedThisFrame() && openingNarration.getIsHidden()) {
            TogglePauseGame();
        }
    }

    public void TogglePauseGame() {
        isGamePaused = !isGamePaused;
        if (isGamePaused) {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            crosshair.SetActive(false);
            pauseMenu.SetActive(true);
            playerController.enabled = false;
            butterflyManager.HideSubtitleForPause();
            Time.timeScale = 0f;
        } else {
            Time.timeScale = 1f;
            butterflyManager.ShowSubtitleAfterPause();
            crosshair.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            pauseMenu.SetActive(false);
            playerController.enabled = true;
        }
    }

    public void MainMenu() {
        Time.timeScale = 1f;
        crosshair.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerController.enabled = true;
        SceneManager.LoadScene("MainMenu");
    }
}
