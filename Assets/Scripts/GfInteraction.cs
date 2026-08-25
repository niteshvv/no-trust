using UnityEngine;

public class GfInteraction : MonoBehaviour, IInteractable {

    [SerializeField] private Animator animator;

    int count = 0;
    public void Interact() {
        count++;
        if (count >= 5) {
            Debug.Log("Stop That...");
            animator.SetTrigger("Touching");
            count = 0;
        }
    }
}
