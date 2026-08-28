using TMPro;
using UnityEngine;

public class ApartmentInteractable : MonoBehaviour, IInteractable {

    [TextArea]
    [SerializeField] private string interactionText;

    [SerializeField] private FinalLevelManager finalLevelManager;
    [SerializeField] private TMP_Text clueSubtitle;

    private bool alreadyInteracted = false;
    public void Interact() {

        clueSubtitle.text = interactionText;

        if (alreadyInteracted)
            return;

        alreadyInteracted = true;

        finalLevelManager.ClueFound();
    }

    public void HideSubtitleForPause() {
        clueSubtitle.gameObject.SetActive(false);
    }

    public void ShowSubtitleAfterPause() {
        clueSubtitle.gameObject.SetActive(true);
    }
}
