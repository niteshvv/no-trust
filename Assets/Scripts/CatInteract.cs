using UnityEngine;
using UnityEngine.Audio;

public class CatInteract : MonoBehaviour, IInteractable {

    [SerializeField] private AudioClip meowSFX;
    private AudioSource audioSource;

    void Awake() {
        audioSource = GetComponent<AudioSource>();
    }
    public void Interact() {

        if (!audioSource.isPlaying) {
            audioSource.PlayOneShot(meowSFX);
        }
    }
}
