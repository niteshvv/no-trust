using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ButterflyManager : MonoBehaviour
{

    private AudioSource audioSource;
    [SerializeField] private AudioClip butterflyCollectSFX;
    [SerializeField] private AudioClip herVoiceSFX;
    [SerializeField] private AudioClip thankSFX;

    [SerializeField] private TMP_Text butterflyCounter;
    [SerializeField] private TMP_Text girlfriendSubtitle;

    [SerializeField] private LevelFade levelFade;
    public enum ButterflyColor {
        Blue,
        Yellow,
        Red,
        White
    }

    [SerializeField] private int butterfliesNeeded = 5;
    [SerializeField] private Color subtitleColor = new Color(1f, 0.75f, 0.85f);

    private ButterflyColor currentColor;
    private int currentCount;
    private int colorChangeCount;
    private int switchAtCount;

    private int[] butterflyCounts = new int[4];

    void Awake() {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        switchAtCount = Random.Range(3, 5);
        ChooseNewColor();
    }

    void ChooseNewColor() {

        ButterflyColor newColor;

        do {
            newColor = (ButterflyColor)Random.Range(0, 4);
        }
        while (newColor == currentColor);

        currentColor = newColor;

        currentCount = butterflyCounts[(int)currentColor];
        UpdateCounter();

        Debug.Log("Girlfriend wants: " + currentColor);
        Debug.Log("Current count: " + currentCount + "/" + butterfliesNeeded);
        CheckProgress(); //could cause weird loop
    }

    public void ButterflyCollected(ButterflyColor color) {

        audioSource.PlayOneShot(butterflyCollectSFX);

        butterflyCounts[(int)color]++;

        if (color == currentColor) {
            currentCount = butterflyCounts[(int)currentColor];
            UpdateCounter();

            if (currentCount >= 1) {
                HideSubtitle();
            }

            Debug.Log(
                currentColor + " collected: " +
                currentCount + "/" + butterfliesNeeded
            );

            CheckProgress();
        }
    }

    void CheckProgress() {
        
        if (colorChangeCount < 2 && currentCount >= switchAtCount && currentCount < butterfliesNeeded) {

            colorChangeCount++;

            switchAtCount = Random.Range(3, 5);

            ChooseNewColor();
            ShowColorChange();
        }
        
        else if (currentCount >= butterfliesNeeded) {
            audioSource.PlayOneShot(thankSFX);
            WinLevel();
        }
    }

    void UpdateCounter() {
        butterflyCounter.text =
            currentColor.ToString() +
            " " +
            currentCount +
            "/" +
            butterfliesNeeded;

        switch (currentColor) {
            case ButterflyColor.Blue:
                butterflyCounter.color = new Color(0.45f, 0.70f, 1.0f);
                break;

            case ButterflyColor.Yellow:
                butterflyCounter.color = new Color(1.0f, 0.85f, 0.40f);
                break;

            case ButterflyColor.Red:
                butterflyCounter.color = new Color(1.0f, 0.40f, 0.40f);
                break;

            case ButterflyColor.White:
                butterflyCounter.color = new Color(0.90f, 0.90f, 0.90f);
                break;
        }
    }

    void UpdateSubtitle() {
        audioSource.PlayOneShot(herVoiceSFX);

        girlfriendSubtitle.color = subtitleColor;

        girlfriendSubtitle.text =
            "Her: Can you get me five butterflies? " +
            currentColor.ToString() +
            " ones.";
    }

    public void ShowFirstRequest() {
        UpdateSubtitle();
    }

    public void ShowColorChange() {

        if (currentCount < butterfliesNeeded) {
            audioSource.PlayOneShot(herVoiceSFX);
        }

        girlfriendSubtitle.color = subtitleColor;

        girlfriendSubtitle.text =
            "Her: " +
            currentColor.ToString() +
            " is what I asked for.";
    }

    void HideSubtitle() {
        girlfriendSubtitle.text = "";
    }

    public void HideSubtitleForPause() {
        girlfriendSubtitle.gameObject.SetActive(false);
    }

    public void ShowSubtitleAfterPause() {
        girlfriendSubtitle.gameObject.SetActive(true);
    }

    void WinLevel() {
        Debug.Log("LEVEL COMPLETE!");

        LevelTimer timer = FindAnyObjectByType<LevelTimer>();

        if (timer != null) {
            timer.StopTimer();
        }

        if (levelFade != null) {
            levelFade.gameObject.SetActive(true);
            StartCoroutine(WinSequence(levelFade));
        }
    }

    IEnumerator WinSequence(LevelFade fade) {
        yield return StartCoroutine(fade.FadeToBlack());

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex + 1
        );
    }
}
