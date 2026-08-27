using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour, IInteractable {

    private bool hasClicked = false;
    public void Interact() {
        if (!hasClicked) {

            transform.position += Vector3.back * 0.08f;

            SceneManager.LoadScene("FirstScene");

            hasClicked = true;
        }
    }
}
