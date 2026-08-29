using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalLevelOutro : MonoBehaviour
{
    [SerializeField] private GameObject crosshair;

    [SerializeField] private GameObject player;
    private FirstPersonController playerController;

    void Start()
    {
        playerController = player.GetComponent<FirstPersonController>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        crosshair.SetActive(false);

        playerController.enabled = false;
    }

    public void MainMenu() {
        crosshair.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerController.enabled = true;
        SceneManager.LoadScene("MainMenu");
    }
}
