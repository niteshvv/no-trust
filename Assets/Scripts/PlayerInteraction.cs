using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 5f;
    private StarterAssets_input inputActions;

    [SerializeField] private TMP_Text clueSubtitle;

    public bool canInteract = true;

    void Awake() {
        Application.targetFrameRate = 60;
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
        if (canInteract && inputActions.Player.Interact.WasPressedThisFrame()) {
            TryInteract();
        }
    }

    void TryInteract() {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide)) {

            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null) {
                interactable.Interact();
            } else {
                if (clueSubtitle != null)
                    clueSubtitle.text = "";
            }
        } else {
            if (clueSubtitle != null)
                clueSubtitle.text = "";
        }
    }
}
