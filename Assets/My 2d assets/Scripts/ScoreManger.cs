using System.Collections; // <--- This is required for Coroutines!
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Vibration Settings")]
    public float vibrateDuration = 0.2f; // How long it shakes
    public float vibrateIntensity = 5f;  // How far it shakes (in pixels)

    // We need to remember where the text started so it doesn't float away
    private Vector3 originalPosition;

    void Start()
    {
        // Make sure it says 0 at the start of the game
        UpdateScoreText();

        // Save the starting position of the text
        if (scoreText != null)
        {
            originalPosition = scoreText.rectTransform.anchoredPosition;
        }
    }

    public void AddScore(int pointsToAdd)
    {
        score += pointsToAdd; // Add the new points to the total
        UpdateScoreText();    // Update the screen

        // Start the shaking effect!
        if (scoreText != null)
        {
            StopAllCoroutines(); // Stop any current shaking so it doesn't glitch if you hit 2 rocks at once
            StartCoroutine(VibrateEffect());
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE : " + score;
        }
    }

    // --- THE VIBRATION CODE ---
    IEnumerator VibrateEffect()
    {
        float elapsed = 0f;

        // While the timer is less than our chosen duration (0.2 seconds)...
        while (elapsed < vibrateDuration)
        {
            // Pick a random fast movement
            float xOffset = Random.Range(-vibrateIntensity, vibrateIntensity);
            float yOffset = Random.Range(-vibrateIntensity, vibrateIntensity);

            // Apply that movement to the text box
            scoreText.rectTransform.anchoredPosition = originalPosition + new Vector3(xOffset, yOffset, 0);

            // Move the timer forward
            elapsed += Time.deltaTime;

            // Wait for the next frame before looping again
            yield return null;
        }

        // Once the timer is done, snap the text perfectly back to its original spot
        scoreText.rectTransform.anchoredPosition = originalPosition;
    }
}
