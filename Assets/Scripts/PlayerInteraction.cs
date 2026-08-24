using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 5f;
    private StarterAssets_input inputActions;

    void Awake() {
        inputActions = new StarterAssets_input();
    }

    void OnEnable() {
        inputActions.Enable();
    }

    void OnDisable() {
        inputActions.Disable();
    }

    void Update()
    {
        if (inputActions.Player.Interact.WasPressedThisFrame()) {
            TryInteract();
        }
    }

    void TryInteract() {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance)) {
            
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null) {
                interactable.Interact();
            }
        }
    }
}
