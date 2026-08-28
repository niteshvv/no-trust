using UnityEngine;

public class ApartmentInteractable : MonoBehaviour, IInteractable {

    [TextArea]
    [SerializeField] private string interactionText;

    [SerializeField] private FinalLevelManager finalLevelManager;

    private bool alreadyInteracted = false;
    public void Interact() {
        if (alreadyInteracted)
            return;

        alreadyInteracted = true;

        Debug.Log(interactionText);

        finalLevelManager.ClueFound();
    }
}
