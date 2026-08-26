using TMPro;
using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    [SerializeField] private float timeLimit = 60f;

    [SerializeField] private TMP_Text timerText;

    [SerializeField] private Color timerColor = new Color(1.0f, 0.90f, 0.70f);

    private float currentTime;
    private bool timerRunning;

    void Start()
    {
        timerText.color = timerColor;
        currentTime = timeLimit;
        timerRunning = false;
    }

   
    void Update()
    {
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 30f && currentTime > 0f) {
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
        Debug.Log("TIME UP!");
    }

    public void StartTimer() {
        timerRunning = true;
    }
}
