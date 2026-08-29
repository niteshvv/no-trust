using UnityEngine;

public class DrinkInteract : MonoBehaviour, IInteractable {

    [SerializeField] private CameraWobble cameraWobble;
    public void Interact() {
        Debug.Log("Interacted with drink");
        cameraWobble.StartWobble();
        Destroy(gameObject);
    }
}
