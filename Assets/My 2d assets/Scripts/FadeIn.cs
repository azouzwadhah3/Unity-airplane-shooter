using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeIn : MonoBehaviour
{
    public Image blackScreen;
    public AudioSource menuMusic; // <--- NEW: A box for your music!
    public float fadeSpeed = 0.5f;

    private float targetVolume; // This remembers how loud the music is supposed to be

    void Start()
    {
        blackScreen.raycastTarget = false;

        // 1. Mute the music at the very beginning
        if (menuMusic != null)
        {
            targetVolume = menuMusic.volume; // Save the volume you set in Unity
            menuMusic.volume = 0f;           // Force it to 0 so it starts silent
        }

        // 2. Start the fade sequence
        if (blackScreen != null)
        {
            StartCoroutine(FadeScreenAndMusic());
        }
    }

    IEnumerator FadeScreenAndMusic()
    {
        Color objectColor = blackScreen.color;

        // Loop until the screen is completely transparent
        while (objectColor.a > 0f)
        {
            // A. Fade OUT the black screen
            objectColor.a -= fadeSpeed * Time.deltaTime;
            blackScreen.color = objectColor;

            // B. Fade IN the music
            if (menuMusic != null)
            {
                // Increase the volume at the exact same speed the screen fades
                menuMusic.volume += (targetVolume * fadeSpeed) * Time.deltaTime;
            }

            // Wait for the next frame
            yield return null;
        }

        // Clean up when the fade is 100% finished
        blackScreen.gameObject.SetActive(false);

        if (menuMusic != null)
        {
            menuMusic.volume = targetVolume; // Ensure the music hits exactly max volume at the end!
        }
    }
}
