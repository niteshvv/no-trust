using StarterAssets;
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    [SerializeField] private float timeLimit = 60f;

    [SerializeField] private TMP_Text timerText;

    [SerializeField] private Color timerColor = new Color(1.0f, 0.90f, 0.70f);

    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private PlayerInteraction interactionScript;
    [SerializeField] private LevelFade levelFade;
    [SerializeField] private AudioClip chimeSFX;

    private AudioSource audioSource;

    private float currentTime;
    private bool timerRunning;
    private bool timerSound;

    void Awake() {
        audioSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        timerText.color = timerColor;
        currentTime = timeLimit;
        timerRunning = false;
        timerSound = false;
    }

   
    void Update()
    {
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 30f && currentTime > 0f) {

            if (!timerSound) {
                audioSource.PlayOneShot(chimeSFX);
                timerSound = true;
            }

            timerText.color = Color.softRed;
            timerText.fontSize = 48f;
        }
        if (currentTime <= 0f) {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerText();
            TimeUp();
            return;
        }

        UpdateTimerText();
    }

    void UpdateTimerText() {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = minutes + ":" + seconds.ToString("00");
    }

    void TimeUp() {
        playerController.enabled = false;
        interactionScript.canInteract = false;
        levelFade.gameObject.SetActive(true);
        StartCoroutine(HandleTimeUp());
    }

    IEnumerator HandleTimeUp() {
        yield return StartCoroutine(levelFade.FadeToGrayscaleAndBlack());

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void StartTimer() {
        timerRunning = true;
    }

    public void StopTimer() {
        timerRunning = false;
    }

    public bool getTimer() {
        return timerRunning;
    }
}
