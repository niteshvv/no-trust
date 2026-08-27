using UnityEngine;

public class StartGame : MonoBehaviour, IInteractable {
    public void Interact() {
        Debug.Log("I interacted with: " + gameObject.name);
    }
}
