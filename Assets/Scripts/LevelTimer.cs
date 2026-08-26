using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    [SerializeField] private float timeLimit = 60f;

    private float currentTime;
    private bool timerRunning;

    void Start()
    {
        currentTime = timeLimit;
        timerRunning = true;
    }

   
    void Update()
    {
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f) {
            currentTime = 0f;
            timerRunning = false;

            TimeUp();
        }
    }

    void TimeUp() {
        Debug.Log("TIME UP!");
    }
}
