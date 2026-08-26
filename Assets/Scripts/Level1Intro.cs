using StarterAssets;
using UnityEngine;

public class Level1Intro : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    private bool isHidden = false;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isHidden = false;

        openingNarration.SetActive(true);
        crosshair.SetActive(false);

        playerController.enabled = false;
    }

    public void StartLevel() {
        openingNarration.SetActive(false);
        crosshair.SetActive(true);

        isHidden = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerController.enabled = true;
    }

    public bool getIsHidden() {
        return isHidden;
    }
}
