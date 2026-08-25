using UnityEngine;

public class ButterflyManager : MonoBehaviour
{
    public enum ButterflyColor {
        Blue,
        Yellow,
        Red,
        White
    }

    [SerializeField] private int butterfliesNeeded = 5;

    private ButterflyColor currentColor;
    private int currentCount;
    private int colorChangeCount;
    private int switchAtCount;

    private int[] butterflyCounts = new int[4];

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

        Debug.Log("Girlfriend wants: " + currentColor);
        Debug.Log("Current count: " + currentCount + "/" + butterfliesNeeded);
    }

    public void ButterflyCollected(ButterflyColor color) {
        butterflyCounts[(int)color]++;

        if (color == currentColor) {
            currentCount = butterflyCounts[(int)currentColor];

            Debug.Log(
                currentColor + " collected: " +
                currentCount + "/" + butterfliesNeeded
            );

            CheckProgress();
        }
    }

    void CheckProgress() {
        
        if (colorChangeCount < 2) {
            if (currentCount >= switchAtCount) {
                colorChangeCount++;

                switchAtCount = Random.Range(3, 5);

                ChooseNewColor();
            }
        }
        
        else {
            if (currentCount >= butterfliesNeeded) {
                Debug.Log("LEVEL COMPLETE!");
            }
        }
    }
}
