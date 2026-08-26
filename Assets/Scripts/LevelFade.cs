using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LevelFade : MonoBehaviour
{
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 2f;

    [SerializeField] private Volume postProcessVolume;
    private ColorAdjustments colorAdjustments;

    void Awake() {
        postProcessVolume.profile.TryGet(out colorAdjustments);
    }

    public IEnumerator FadeToBlack() {
        float elapsed = 0f;

        Color color = fadeOverlay.color;
        color.a = 0f;
        fadeOverlay.color = color;

        while (elapsed < fadeDuration) {
            elapsed += Time.deltaTime;

            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            fadeOverlay.color = color;

            yield return null;
        }

        color.a = 1f;
        fadeOverlay.color = color;
    }

    public IEnumerator FadeToGrayscaleAndBlack() {
        float elapsed = 0f;

        Color color = fadeOverlay.color;
        color.a = 0f;
        fadeOverlay.color = color;

        while (elapsed < fadeDuration) {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            // Gradually remove colour
            colorAdjustments.saturation.value = Mathf.Lerp(0f, -100f, progress);

            // Gradually fade to black
            color.a = progress;
            fadeOverlay.color = color;

            yield return null;
        }

        colorAdjustments.saturation.value = -100f;
        color.a = 1f;
        fadeOverlay.color = color;
    }
}
