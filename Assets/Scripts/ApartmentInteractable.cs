using UnityEngine;

public class ApartmentInteractable : MonoBehaviour, IInteractable {
    public void Interact() {
        Debug.Log("Interacted with " + gameObject.name);
    }
}
