using StarterAssets;
using UnityEngine;

public class FinalLevelIntro1 : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration1;
    [SerializeField] private GameObject openingNarration2;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private LevelTimer levelTimer;

    private bool isHidden = false;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();
        levelTimer = FindAnyObjectByType<LevelTimer>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isHidden = false;

        crosshair.SetActive(false);
        openingNarration1.SetActive(true);

        playerController.enabled = false;
    }

    public void NextNarration() {
        openingNarration1.SetActive(false);

        isHidden = true;

        openingNarration2.SetActive(true);
    }

    public bool getIsHidden() {
        return isHidden;
    }
}
