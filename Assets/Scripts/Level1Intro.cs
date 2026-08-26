using StarterAssets;
using UnityEngine;

public class Level1Intro : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private ButterflyManager butterflyManager;

    private LevelTimer levelTimer;

    private bool isHidden = false;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();
        levelTimer = FindAnyObjectByType<LevelTimer>();
        butterflyManager = FindAnyObjectByType<ButterflyManager>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isHidden = false;

        crosshair.SetActive(false);
        openingNarration.SetActive(true);

        playerController.enabled = false;
    }

    public void StartLevel() {
        openingNarration.SetActive(false);
        crosshair.SetActive(true);

        isHidden = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerController.enabled = true;

        levelTimer.StartTimer();
        butterflyManager.ShowFirstRequest();
    }

    public bool getIsHidden() {
        return isHidden;
    }
}
