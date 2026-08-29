using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalLevelManager : MonoBehaviour
{
    [SerializeField] private TMP_Text clueCounter;
    [SerializeField] private LevelFade levelFade;

    private int cluesFound = 0;
    private int totalClues = 5;

    public void ClueFound() {
        cluesFound++;

        clueCounter.text = "Suspicious things " + cluesFound + "/" + totalClues;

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

        SceneManager.LoadScene("MainMenu");

        Debug.Log("FINAL LEVEL COMPLETE!");
    }
}
