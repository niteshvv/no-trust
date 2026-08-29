using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalLevelManager : MonoBehaviour
{
    [SerializeField] private TMP_Text clueCounter;
    [SerializeField] private LevelFade levelFade;
    [SerializeField] private GameObject endingNarration;

    private int cluesFound = 0;
    private int totalClues = 5;

    public void ClueFound() {
        cluesFound++;

        clueCounter.text = "Odd things " + cluesFound + "/" + totalClues;

        Debug.Log("Clue found: " + cluesFound + "/" + totalClues);

        if (cluesFound >= totalClues) {
            levelFade.gameObject.SetActive(true);
            StartCoroutine(CompleteLevel());
        }
    }

    IEnumerator CompleteLevel() {
        
        LevelTimer timer = FindAnyObjectByType<LevelTimer>();

        if (timer != null) {
            timer.StopTimer();
        }

        yield return StartCoroutine(levelFade.FadeToBlack());

        endingNarration.SetActive(true);

        Debug.Log("FINAL LEVEL COMPLETE!");
    }
}
