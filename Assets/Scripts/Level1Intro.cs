using UnityEngine;

public class Level1Intro : MonoBehaviour
{
    [SerializeField] private GameObject openingNarration;
    [SerializeField] private GameObject crosshair;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        openingNarration.SetActive(true);
        crosshair.SetActive(false);
    }

    public void StartLevel() {
        openingNarration.SetActive(false);
        crosshair.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
