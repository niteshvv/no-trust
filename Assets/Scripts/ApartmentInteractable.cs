using UnityEngine;

public class ApartmentInteractable : MonoBehaviour, IInteractable {

    [TextArea]
    [SerializeField] private string interactionText;
    public void Interact() {
        Debug.Log("Interacted with " + gameObject.name);
    }
}
