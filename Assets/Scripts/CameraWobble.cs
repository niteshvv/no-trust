using UnityEngine;

public class CameraWobble : MonoBehaviour
{
    public float wobbleAmount = 2f;
    public float wobbleSpeed = 5f;
    public float wobbleDuration = 5f;

    private float timer = 0f;
    private Quaternion originalRotation;

    void Start() {
        originalRotation = transform.localRotation;
    }

    void Update() {
        if (timer > 0) {
            timer -= Time.deltaTime;

            float x = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;
            float z = Mathf.Cos(Time.time * wobbleSpeed * 0.8f) * wobbleAmount;

            transform.localRotation = originalRotation * Quaternion.Euler(x, 0, z);

            if (timer <= 0) {
                transform.localRotation = originalRotation;
            }
        }
    }

    public void StartWobble() {
        timer = wobbleDuration;
    }
}
