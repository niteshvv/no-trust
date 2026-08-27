using UnityEngine;

public class ExitGame : MonoBehaviour, IInteractable {

    private bool hasClicked = false;
    public void Interact() {
        if (!hasClicked) {

            transform.position += Vector3.back * 0.08f;

            Application.Quit();

            hasClicked = true;
        }
    }
}
