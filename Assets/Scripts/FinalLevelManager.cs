using TMPro;
using UnityEngine;

public class FinalLevelManager : MonoBehaviour
{
    [SerializeField] private TMP_Text clueCounter;

    private int cluesFound = 0;
    private int totalClues = 5;

    public void ClueFound() {
        cluesFound++;

        clueCounter.text = "Clues found: " + cluesFound + "/" + totalClues;

        Debug.Log("Clue found: " + cluesFound + "/" + totalClues);
    }
}
