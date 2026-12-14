using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private const string MenuSceneName = "Menu";
    private const string DefaultFinalScorePrefix = "Total Score: ";
    private const string GameOverLabel = "GAME OVER";
    private const string LevelCompleteLabel = "LEVEL COMPLETE";
    private const string PauseLabel = "Pause";
    private const string ResumeLabel = "Resume";

    public GameObject gameOverPanel;
    public AudioSource backgroundMusic;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI endTitleText;
    public TextMeshProUGUI levelCompleteTitleText;
    public TextMeshProUGUI pauseButtonText;
    public Image levelProgressFill;
    public TextMeshProUGUI levelProgressPercentText;
    public int maxLives = 3;
    public Transform sceneHeartsRoot;
    public Sprite heartSprite;
    public Vector2 heartsOffset = new Vector2(32f, -128f);
    public Vector2 heartSize = new Vector2(42f, 42f);
    public float heartSpacing = 8f;
    public float heartsVibrateDuration = 0.2f;
    public float heartsVibrateIntensity = 5f;
    public float damageCooldown = 1f;
    public GameObject playerExplosionEffect;
    public bool completeLevelWhenMusicEnds = true;
    public float levelDurationOverride = 0f;
    public RectTransform[] floatingGameOverTextTargets;
    public float gameOverFloatDistance = 8f;
    public float gameOverFloatSpeed = 1.4f;
    public float gameOverFloatOffsetStep = 0.5f;

    private ScoreManager scoreManager;
    private string finalScorePrefix = DefaultFinalScorePrefix;
    private bool isPaused;
    private bool shouldResumeBackgroundMusic;
    private bool gameHasEnded;
    private bool songStarted;
    private float lastMusicTime;
    private float levelStartTime;
    private float pausedAtTime;
    private float pausedDuration;
    private Vector2[] floatingGameOverBasePositions;
    private int currentLives;
    private float lastDamageTime = -999f;
    private Image[] heartImages;
    private SpriteRenderer[] heartRenderers;
    private RectTransform heartsPanel;
    private Vector2 heartsPanelBasePosition;
    private Transform heartsWorldRoot;
    private Vector3 heartsWorldBasePosition;
    private Coroutine heartsVibrateCoroutine;
    private bool playerDestroyed;

    public float CurrentLevelProgress { get; private set; }

    void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        gameHasEnded = false;
        playerDestroyed = false;
        songStarted = false;
        lastMusicTime = 0f;
        levelStartTime = Time.unscaledTime;
        pausedAtTime = 0f;
        pausedDuration = 0f;
        scoreManager = FindObjectOfType<ScoreManager>();
        finalScoreText = ResolveFinalScoreText();
        endTitleText = ResolveEndTitleText();
        levelCompleteTitleText = ResolveLevelCompleteTitleText();
        pauseButtonText = ResolvePauseButtonText();
        levelProgressFill = ResolveLevelProgressFill();
        levelProgressPercentText = ResolveLevelProgressPercentText();
        currentLives = Mathf.Max(1, maxLives);
        BuildLivesDisplay();
        UpdateLivesUi();
        CacheGameOverFloatPositions();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (finalScoreText != null)
        {
            string configuredText = finalScoreText.text;
            if (!string.IsNullOrWhiteSpace(configuredText))
            {
                finalScorePrefix = configuredText.TrimEnd();

                if (!finalScorePrefix.EndsWith(" "))
                {
                    finalScorePrefix += " ";
                }
            }
        }

        StartLevelMusic();
        SetLevelProgress(0f);
        UpdatePauseButtonLabel();
    }

    void Update()
    {
        AnimateGameOverText();
        UpdateMusicProgress();
        CheckForMusicEnd();
    }

    public void TriggerGameOver()
    {
        if (gameHasEnded)
        {
            return;
        }

        gameHasEnded = true;
        ResumeGameState(false);

        if (scoreManager == null)
        {
            scoreManager = FindObjectOfType<ScoreManager>();
        }

        if (finalScoreText == null)
        {
            finalScoreText = ResolveFinalScoreText();
        }

        ShowEndPanel(GameOverLabel);
    }

    public void DamagePlayer()
    {
        if (gameHasEnded || Time.time < lastDamageTime + damageCooldown)
        {
            return;
        }

        lastDamageTime = Time.time;
        currentLives = Mathf.Max(0, currentLives - 1);
        FlashPlayer();
        UpdateLivesUi();
        VibrateHearts();

        if (currentLives <= 0)
        {
            DestroyPlayer();
            TriggerGameOver();
        }
    }

    public void CompleteLevel()
    {
        if (gameHasEnded)
        {
            return;
        }

        gameHasEnded = true;
        isPaused = false;
        Time.timeScale = 0f;
        SetLevelProgress(1f);
        ShowEndPanel(LevelCompleteLabel);
        UpdatePauseButtonLabel();
    }

    public void TogglePause()
    {
        if (gameOverPanel != null && gameOverPanel.activeSelf)
        {
            return;
        }

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        shouldResumeBackgroundMusic = backgroundMusic != null && backgroundMusic.isPlaying;

        if (shouldResumeBackgroundMusic)
        {
            backgroundMusic.Pause();
        }

        pausedAtTime = Time.unscaledTime;
        UpdatePauseButtonLabel();
    }

    public void ResumeGame()
    {
        ResumeGameState();
    }

    public void RestartGame()
    {
        ResumeGameState(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        ResumeGameState(false);
        SceneManager.LoadScene(MenuSceneName);
    }

    private void ResumeGameState(bool resumeMusic = true)
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (backgroundMusic != null)
        {
            if (resumeMusic && shouldResumeBackgroundMusic)
            {
                backgroundMusic.UnPause();
                pausedDuration += Time.unscaledTime - pausedAtTime;
            }
            else
            {
                backgroundMusic.Stop();
            }
        }

        shouldResumeBackgroundMusic = false;
        UpdatePauseButtonLabel();
    }

    private void ShowEndPanel(string title)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (endTitleText == null)
        {
            endTitleText = ResolveEndTitleText();
        }

        if (levelCompleteTitleText == null)
        {
            levelCompleteTitleText = ResolveLevelCompleteTitleText();
        }

        bool isLevelComplete = title == LevelCompleteLabel;

        if (endTitleText != null)
        {
            endTitleText.text = GameOverLabel;
            endTitleText.gameObject.SetActive(!isLevelComplete);
        }

        if (levelCompleteTitleText != null)
        {
            levelCompleteTitleText.text = LevelCompleteLabel;
            levelCompleteTitleText.gameObject.SetActive(isLevelComplete);
        }

        if (finalScoreText != null)
        {
            int finalScore = scoreManager != null ? scoreManager.score : 0;
            finalScoreText.text = finalScorePrefix + finalScore;
        }
    }

    private void DestroyPlayer()
    {
        if (playerDestroyed)
        {
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            return;
        }

        playerDestroyed = true;

        if (playerExplosionEffect != null)
        {
            Instantiate(playerExplosionEffect, player.transform.position, Quaternion.identity);
        }

        Destroy(player);
    }

    private void FlashPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            return;
        }

        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.FlashOnHit();
        }
    }

    private void UpdateMusicProgress()
    {
        if (gameHasEnded || backgroundMusic == null || backgroundMusic.clip == null)
        {
            return;
        }

        float duration = GetLevelDuration();
        float currentTime = backgroundMusic.isPlaying ? backgroundMusic.time : Time.unscaledTime - levelStartTime - pausedDuration;
        SetLevelProgress(duration > 0f ? currentTime / duration : 0f);
        lastMusicTime = backgroundMusic.time;

        if (backgroundMusic.isPlaying)
        {
            songStarted = true;

            if (completeLevelWhenMusicEnds && !backgroundMusic.loop && lastMusicTime >= backgroundMusic.clip.length - 0.1f)
            {
                CompleteLevel();
            }
        }
    }

    private void CheckForMusicEnd()
    {
        if (!completeLevelWhenMusicEnds || gameHasEnded || isPaused || backgroundMusic == null || backgroundMusic.clip == null)
        {
            return;
        }

        if (backgroundMusic.isPlaying)
        {
            songStarted = true;
            return;
        }

        if (songStarted && !backgroundMusic.loop && lastMusicTime >= backgroundMusic.clip.length - 0.1f)
        {
            CompleteLevel();
        }
    }

    private void SetLevelProgress(float progress)
    {
        if (levelProgressFill != null)
        {
            levelProgressFill.fillAmount = Mathf.Clamp01(progress);
        }

        CurrentLevelProgress = Mathf.Clamp01(progress);

        if (levelProgressPercentText != null)
        {
            levelProgressPercentText.text = Mathf.RoundToInt(CurrentLevelProgress * 100f) + "%";
        }
    }

    private void BuildLivesDisplay()
    {
        if (UseSceneHearts())
        {
            return;
        }

        BuildLivesUi();
    }

    private bool UseSceneHearts()
    {
        Transform heartsRoot = sceneHeartsRoot;
        if (heartsRoot == null)
        {
            GameObject heartsObject = GameObject.Find("Harts");
            heartsRoot = heartsObject != null ? heartsObject.transform : null;
        }

        if (heartsRoot == null)
        {
            return false;
        }

        SpriteRenderer[] renderers = heartsRoot.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0)
        {
            return false;
        }

        Array.Sort(renderers, (left, right) => left.transform.position.x.CompareTo(right.transform.position.x));
        maxLives = renderers.Length;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);
        heartRenderers = renderers;
        heartImages = null;
        heartsWorldRoot = heartsRoot;
        heartsWorldBasePosition = heartsRoot.localPosition;
        heartsPanel = null;
        HideGeneratedLivesPanel();
        return true;
    }

    private void HideGeneratedLivesPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Transform generatedPanel = canvas.transform.Find("LivesPanel");
        if (generatedPanel != null)
        {
            generatedPanel.gameObject.SetActive(false);
        }
    }

    private void BuildLivesUi()
    {
        if (heartSprite == null)
        {
            return;
        }

        int livesToBuild = Mathf.Max(1, maxLives);
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Transform existingPanel = canvas.transform.Find("LivesPanel");
        GameObject panelObject = existingPanel != null ? existingPanel.gameObject : new GameObject("LivesPanel", typeof(RectTransform));
        RectTransform panel = panelObject.GetComponent<RectTransform>();
        panel.SetParent(canvas.transform, false);
        panel.anchorMin = new Vector2(0f, 1f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, 1f);
        panel.anchoredPosition = heartsOffset;
        panel.sizeDelta = new Vector2((heartSize.x * livesToBuild) + (heartSpacing * Mathf.Max(0, livesToBuild - 1)), heartSize.y);
        heartsPanel = panel;
        heartsPanelBasePosition = panel.anchoredPosition;

        HorizontalLayoutGroup layout = panelObject.GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
        {
            layout = panelObject.AddComponent<HorizontalLayoutGroup>();
        }

        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.spacing = heartSpacing;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        heartImages = new Image[livesToBuild];
        for (int i = 0; i < livesToBuild; i++)
        {
            Transform existingHeart = panel.Find("Heart" + (i + 1));
            GameObject heartObject = existingHeart != null ? existingHeart.gameObject : new GameObject("Heart" + (i + 1), typeof(RectTransform), typeof(Image));
            RectTransform heartTransform = heartObject.GetComponent<RectTransform>();
            heartTransform.SetParent(panel, false);
            heartTransform.sizeDelta = heartSize;

            Image heartImage = heartObject.GetComponent<Image>();
            heartImage.sprite = heartSprite;
            heartImage.preserveAspect = true;
            heartImage.raycastTarget = false;
            heartImages[i] = heartImage;
        }
    }

    private void VibrateHearts()
    {
        if (heartsPanel == null && heartsWorldRoot == null)
        {
            return;
        }

        if (heartsVibrateCoroutine != null)
        {
            StopCoroutine(heartsVibrateCoroutine);
            ResetHeartsPosition();
        }

        heartsVibrateCoroutine = StartCoroutine(VibrateHeartsEffect());
    }

    private IEnumerator VibrateHeartsEffect()
    {
        float elapsed = 0f;

        while (elapsed < heartsVibrateDuration)
        {
            float xOffset = UnityEngine.Random.Range(-heartsVibrateIntensity, heartsVibrateIntensity);
            float yOffset = UnityEngine.Random.Range(-heartsVibrateIntensity, heartsVibrateIntensity);

            if (heartsPanel != null)
            {
                heartsPanel.anchoredPosition = heartsPanelBasePosition + new Vector2(xOffset, yOffset);
            }
            else if (heartsWorldRoot != null)
            {
                float worldScale = 0.01f;
                heartsWorldRoot.localPosition = heartsWorldBasePosition + new Vector3(xOffset * worldScale, yOffset * worldScale, 0f);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        ResetHeartsPosition();
        heartsVibrateCoroutine = null;
    }

    private void ResetHeartsPosition()
    {
        if (heartsPanel != null)
        {
            heartsPanel.anchoredPosition = heartsPanelBasePosition;
        }
        else if (heartsWorldRoot != null)
        {
            heartsWorldRoot.localPosition = heartsWorldBasePosition;
        }
    }

    private void UpdateLivesUi()
    {
        if (heartRenderers != null)
        {
            for (int i = 0; i < heartRenderers.Length; i++)
            {
                if (heartRenderers[i] != null)
                {
                    heartRenderers[i].enabled = i < currentLives;
                }
            }

            return;
        }

        if (heartImages == null)
        {
            return;
        }

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].enabled = i < currentLives;
            }
        }
    }

    private void StartLevelMusic()
    {
        if (backgroundMusic == null || backgroundMusic.clip == null)
        {
            return;
        }

        backgroundMusic.loop = false;
        backgroundMusic.time = 0f;
        backgroundMusic.Play();
        songStarted = true;
        levelStartTime = Time.unscaledTime;
    }

    private float GetLevelDuration()
    {
        if (levelDurationOverride > 0f)
        {
            return levelDurationOverride;
        }

        return backgroundMusic != null && backgroundMusic.clip != null ? backgroundMusic.clip.length : 0f;
    }

    private void UpdatePauseButtonLabel()
    {
        if (pauseButtonText != null)
        {
            pauseButtonText.text = isPaused ? ResumeLabel : PauseLabel;
        }
    }

    private TextMeshProUGUI ResolveFinalScoreText()
    {
        if (finalScoreText != null)
        {
            return finalScoreText;
        }

        if (gameOverPanel == null)
        {
            return null;
        }

        TextMeshProUGUI[] texts = gameOverPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        return Array.Find(texts, text => text.gameObject.name == "FinalScoreText");
    }

    private TextMeshProUGUI ResolvePauseButtonText()
    {
        if (pauseButtonText != null)
        {
            return pauseButtonText;
        }

        TextMeshProUGUI[] texts = FindObjectsOfType<TextMeshProUGUI>(true);
        return Array.Find(texts, text => text.text == PauseLabel || text.gameObject.name == "PauseButtonText");
    }

    private TextMeshProUGUI ResolveEndTitleText()
    {
        if (endTitleText != null)
        {
            return endTitleText;
        }

        if (gameOverPanel == null)
        {
            return null;
        }

        TextMeshProUGUI[] texts = gameOverPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        return Array.Find(texts, text => text.text == GameOverLabel || text.gameObject.name == "gameover");
    }

    private TextMeshProUGUI ResolveLevelCompleteTitleText()
    {
        if (levelCompleteTitleText != null)
        {
            return levelCompleteTitleText;
        }

        if (gameOverPanel == null)
        {
            return null;
        }

        TextMeshProUGUI[] texts = gameOverPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        return Array.Find(texts, text => text.text == LevelCompleteLabel || text.gameObject.name == "LevelCompleteText");
    }

    private Image ResolveLevelProgressFill()
    {
        if (levelProgressFill != null)
        {
            return levelProgressFill;
        }

        GameObject progressFillObject = GameObject.Find("ProgressFill");
        return progressFillObject != null ? progressFillObject.GetComponent<Image>() : null;
    }

    private TextMeshProUGUI ResolveLevelProgressPercentText()
    {
        if (levelProgressPercentText != null)
        {
            return levelProgressPercentText;
        }

        GameObject percentTextObject = GameObject.Find("ProgressPercentText");
        return percentTextObject != null ? percentTextObject.GetComponent<TextMeshProUGUI>() : null;
    }

    private void CacheGameOverFloatPositions()
    {
        if (floatingGameOverTextTargets == null)
        {
            floatingGameOverBasePositions = Array.Empty<Vector2>();
            return;
        }

        floatingGameOverBasePositions = new Vector2[floatingGameOverTextTargets.Length];
        for (int i = 0; i < floatingGameOverTextTargets.Length; i++)
        {
            if (floatingGameOverTextTargets[i] != null)
            {
                floatingGameOverBasePositions[i] = floatingGameOverTextTargets[i].anchoredPosition;
            }
        }
    }

    private void AnimateGameOverText()
    {
        if (floatingGameOverTextTargets == null || floatingGameOverBasePositions == null)
        {
            return;
        }

        float time = Time.unscaledTime * gameOverFloatSpeed;
        for (int i = 0; i < floatingGameOverTextTargets.Length; i++)
        {
            RectTransform target = floatingGameOverTextTargets[i];
            if (target == null)
            {
                continue;
            }

            float verticalOffset = Mathf.Sin(time + (i * gameOverFloatOffsetStep)) * gameOverFloatDistance;
            target.anchoredPosition = floatingGameOverBasePositions[i] + (Vector2.up * verticalOffset);
        }
    }
}
