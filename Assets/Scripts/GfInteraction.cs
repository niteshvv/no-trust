using UnityEngine;

public class GfInteraction : MonoBehaviour, IInteractable {

    [SerializeField] private Animator animator;

    private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;

    int count = 0;

    void Awake() {
        audioSource = GetComponent<AudioSource>();
    }
    public void Interact() {
        count++;
        if (count >= 3) {
            audioSource.PlayOneShot(audioClip);
            animator.SetTrigger("Touching");
            count = 0;
        }
    }
}
