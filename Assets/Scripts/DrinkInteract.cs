using UnityEngine;

public class DrinkInteract : MonoBehaviour, IInteractable {

    [SerializeField] private CameraWobble cameraWobble;
    [SerializeField] private AudioClip drinkingSFX;
    [SerializeField] private AudioSource audioSource;

    public void Interact() {
        audioSource.PlayOneShot(drinkingSFX);
        cameraWobble.StartWobble();
        Destroy(gameObject);
    }
}
