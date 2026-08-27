using UnityEngine;

public class ExitGame : MonoBehaviour, IInteractable {
    public void Interact() {
        Debug.Log("I interacted with: " + gameObject.name);
    }
}
