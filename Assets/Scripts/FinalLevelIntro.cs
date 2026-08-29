using StarterAssets;
using UnityEngine;

public class FinalLevelIntro : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration;
    [SerializeField] private GameObject openingNarration1;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        crosshair.SetActive(false);
        openingNarration.SetActive(true);

        playerController.enabled = false;
    }

    public void NextNarration() {
        openingNarration.SetActive(false);

        openingNarration1.SetActive(true);
    }
}
