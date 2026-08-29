using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuFinal : MonoBehaviour
{
    [SerializeField] private FinalLevelIntro openingNarration;
    [SerializeField] private FinalLevelIntro1 openingNarration1;
    [SerializeField] private FinalLevelIntro2 openingNarration2;
    [SerializeField] private FinalLevelOutro endingNarration;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject pauseMenu;

    private StarterAssets_input inputActions;

    private bool isGamePaused = false;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private ApartmentInteractable apartmentInteractable;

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
        apartmentInteractable = FindAnyObjectByType<ApartmentInteractable>();
        pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (inputActions.Player.Pause.WasPressedThisFrame() && 
            openingNarration.getIsHidden() && 
            openingNarration1.getIsHidden() && 
            openingNarration2.getIsHidden() && 
            endingNarration.getIsHidden()) {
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
            apartmentInteractable.HideSubtitleForPause();
            Time.timeScale = 0f;
        } else {
            Time.timeScale = 1f;
            apartmentInteractable.ShowSubtitleAfterPause();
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
