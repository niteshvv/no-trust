using TMPro;
using UnityEngine;

public class ApartmentInteractable : MonoBehaviour, IInteractable {

    [TextArea]
    [SerializeField] private string interactionText;

    [SerializeField] private FinalLevelManager finalLevelManager;
    [SerializeField] private TMP_Text clueSubtitle;

    private bool alreadyInteracted = false;
    public void Interact() {
        if (alreadyInteracted)
            return;

        alreadyInteracted = true;

        Debug.Log(interactionText);

        clueSubtitle.text = interactionText;

        finalLevelManager.ClueFound();
    }
}
