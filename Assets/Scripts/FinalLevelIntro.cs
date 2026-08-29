using StarterAssets;
using UnityEngine;

public class FinalLevelIntro : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration;
    [SerializeField] private GameObject openingNarration1;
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

        crosshair.SetActive(false);
        openingNarration.SetActive(true);

        playerController.enabled = false;
    }

    public void NextNarration() {
        openingNarration.SetActive(false);

        isHidden = true;

        openingNarration1.SetActive(true);
    }

    public bool getIsHidden() {
        return isHidden;
    }
}
