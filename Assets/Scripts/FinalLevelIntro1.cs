using StarterAssets;
using UnityEngine;

public class FinalLevelIntro1 : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration1;
    [SerializeField] private GameObject openingNarration2;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        crosshair.SetActive(false);
        openingNarration1.SetActive(true);

        playerController.enabled = false;
    }

    public void NextNarration() {
        openingNarration1.SetActive(false);

        openingNarration2.SetActive(true);
    }
}
