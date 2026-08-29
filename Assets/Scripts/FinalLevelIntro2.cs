using StarterAssets;
using UnityEngine;

public class FinalLevelIntro2 : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration2;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private LevelTimer levelTimer;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();
        levelTimer = FindAnyObjectByType<LevelTimer>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        crosshair.SetActive(false);
        openingNarration2.SetActive(true);

        playerController.enabled = false;
    }

    public void StartLevel() {
        openingNarration2.SetActive(false);
        crosshair.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerController.enabled = true;

        levelTimer.StartTimer();
    }
}
