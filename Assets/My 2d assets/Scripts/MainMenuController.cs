using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuController : MonoBehaviour
{
    private const string GameSceneName = "SampleScene";

    public GameObject instructionPanel;
    public GameObject mainMenuGroup;
    public RectTransform[] floatingTextTargets;
    public float floatDistance = 8f;
    public float floatSpeed = 1.2f;
    public float floatOffsetStep = 0.45f;

    private Vector2[] baseAnchoredPositions;

    private void Awake()
    {
        CacheFloatingTextPositions();
        SetInstructionsVisible(false);
    }

    private void Update()
    {
        AnimateFloatingText();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting the game!");
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenInstructions()
    {
        SetInstructionsVisible(true);
    }

    public void CloseInstructions()
    {
        SetInstructionsVisible(false);
    }

    private void SetInstructionsVisible(bool visible)
    {
        if (instructionPanel == null || mainMenuGroup == null)
        {
            Debug.LogWarning("MainMenuController is missing menu references.");
            return;
        }

        instructionPanel.SetActive(visible);
        mainMenuGroup.SetActive(!visible);
    }

    private void CacheFloatingTextPositions()
    {
        if (floatingTextTargets == null)
        {
            baseAnchoredPositions = System.Array.Empty<Vector2>();
            return;
        }

        baseAnchoredPositions = new Vector2[floatingTextTargets.Length];
        for (int i = 0; i < floatingTextTargets.Length; i++)
        {
            if (floatingTextTargets[i] != null)
            {
                baseAnchoredPositions[i] = floatingTextTargets[i].anchoredPosition;
            }
        }
    }

    private void AnimateFloatingText()
    {
        if (floatingTextTargets == null || baseAnchoredPositions == null)
        {
            return;
        }

        float time = Time.unscaledTime * floatSpeed;
        for (int i = 0; i < floatingTextTargets.Length; i++)
        {
            RectTransform target = floatingTextTargets[i];
            if (target == null)
            {
                continue;
            }

            float verticalOffset = Mathf.Sin(time + (i * floatOffsetStep)) * floatDistance;
            target.anchoredPosition = baseAnchoredPositions[i] + (Vector2.up * verticalOffset);
        }
    }
}
