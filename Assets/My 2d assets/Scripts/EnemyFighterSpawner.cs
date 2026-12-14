using System.Collections;
using UnityEngine;

public class EnemyFighterSpawner : MonoBehaviour
{
    public Sprite fighterSprite;
    [Header("Bullet")]
    public GameObject bulletPrefab;
    [Header("Effects")]
    public UnityEngine.Object enemyExplosionEffect;
    public float startAtLevelProgress = 0.04f;
    public float stopAtLevelProgress = 0.92f;
    public float firstWaveDelay = 1.2f;
    public float waveInterval = 4f;
    public float warningDuration = 0.45f;
    public float fighterScale = 6.2f;
    public float dashSpeed = 7f;
    public float diveSpeed = 5.8f;
    public int fighterSortingOrder = 20;
    public int bulletSortingOrder = 21;

    private GameManager gameManager;
    private Camera mainCamera;
    private float nextWaveTime;
    private bool wavesStarted;
    private Sprite warningSprite;
    private Sprite engineFlameSprite;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        mainCamera = Camera.main;
        warningSprite = CreateMarkerSprite();
        engineFlameSprite = CreateEngineFlameSprite();
    }

    void Update()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
            return;
        }

        if (fighterSprite == null ||
            gameManager.CurrentLevelProgress < startAtLevelProgress ||
            gameManager.CurrentLevelProgress > stopAtLevelProgress)
        {
            return;
        }

        if (!wavesStarted)
        {
            wavesStarted = true;
            nextWaveTime = Time.time + firstWaveDelay;
        }

        if (Time.time >= nextWaveTime)
        {
            nextWaveTime = Time.time + waveInterval;
            SpawnRandomWave();
        }
    }

    void SpawnRandomWave()
    {
        int pattern = Random.Range(0, 4);

        if (pattern == 0)
        {
            StartCoroutine(SpawnDiveWave());
        }
        else if (pattern == 1)
        {
            StartCoroutine(SpawnDashWave());
        }
        else
        {
            StartCoroutine(pattern == 2 ? SpawnVFormation() : SpawnCrossfireWave());
        }
    }

    IEnumerator SpawnDiveWave()
    {
        Bounds2D bounds = GetBounds();
        int count = 2;

        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Lerp(bounds.left + 1f, bounds.right - 1f, (i + 1f) / (count + 1f));
            Vector3 position = new Vector3(x, bounds.top + 0.8f, -2f);
            ShowWarning(new Vector3(x, bounds.top - 0.25f, -2f), new Vector3(0.45f, 0.9f, 1f));
            StartCoroutine(SpawnAfterWarning(position, Vector3.down * diveSpeed, 180f, 0.25f + i * 0.15f));
        }

        yield return null;
    }

    IEnumerator SpawnDashWave()
    {
        Bounds2D bounds = GetBounds();
        int fromLeft = Random.value > 0.5f ? 1 : -1;
        float y = Random.Range(bounds.bottom + 1.4f, bounds.top - 1.4f);
        float startX = fromLeft > 0 ? bounds.left - 1.2f : bounds.right + 1.2f;
        float warningX = fromLeft > 0 ? bounds.left + 0.35f : bounds.right - 0.35f;
        Vector3 velocity = Vector3.right * fromLeft * dashSpeed;
        float rotation = fromLeft > 0 ? -90f : 90f;

        ShowWarning(new Vector3(warningX, y, -2f), new Vector3(0.9f, 0.45f, 1f));
        StartCoroutine(SpawnAfterWarning(new Vector3(startX, y, -2f), velocity, rotation, 0.35f));
        yield return null;
    }

    IEnumerator SpawnVFormation()
    {
        Bounds2D bounds = GetBounds();
        float centerX = Random.Range(bounds.left + 1.8f, bounds.right - 1.8f);
        Vector3[] offsets =
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(-0.9f, 0.65f, 0f),
            new Vector3(0.9f, 0.65f, 0f)
        };

        ShowWarning(new Vector3(centerX, bounds.top - 0.25f, -2f), new Vector3(2.6f, 0.9f, 1f));

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector3 position = new Vector3(centerX, bounds.top + 0.8f, -2f) + offsets[i];
            StartCoroutine(SpawnAfterWarning(position, Vector3.down * (diveSpeed * 0.85f), 180f, 0.1f + i * 0.08f));
        }

        yield return null;
    }

    IEnumerator SpawnCrossfireWave()
    {
        Bounds2D bounds = GetBounds();
        float yA = Random.Range(bounds.bottom + 1.2f, bounds.top - 2f);
        float yB = Mathf.Clamp(yA + Random.Range(1f, 2f), bounds.bottom + 1.2f, bounds.top - 1f);

        ShowWarning(new Vector3(bounds.left + 0.35f, yA, -2f), new Vector3(0.9f, 0.45f, 1f));
        ShowWarning(new Vector3(bounds.right - 0.35f, yB, -2f), new Vector3(0.9f, 0.45f, 1f));

        StartCoroutine(SpawnAfterWarning(new Vector3(bounds.left - 1.2f, yA, -2f), Vector3.right * dashSpeed, -90f, 0.2f));
        StartCoroutine(SpawnAfterWarning(new Vector3(bounds.right + 1.2f, yB, -2f), Vector3.left * dashSpeed, 90f, 0.35f));
        yield return null;
    }

    IEnumerator SpawnAfterWarning(Vector3 position, Vector3 velocity, float rotationZ, float extraDelay)
    {
        yield return new WaitForSeconds(warningDuration + extraDelay);
        SpawnFighter(position, velocity, rotationZ);
    }

    void SpawnFighter(Vector3 position, Vector3 velocity, float rotationZ)
    {
        GameObject fighter = new GameObject("EnemyFighter");
        fighter.transform.position = position;
        fighter.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);
        fighter.transform.localScale = Vector3.one * fighterScale;

        SpriteRenderer renderer = fighter.AddComponent<SpriteRenderer>();
        renderer.sprite = fighterSprite;
        renderer.sortingOrder = fighterSortingOrder;

        BoxCollider2D collider = fighter.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.5f, 0.5f);

        EnemyFighter enemy = fighter.AddComponent<EnemyFighter>();
        enemy.velocity = velocity;
        enemy.fireDelay = Random.Range(0.2f, 0.55f);
        enemy.fireInterval = 0.25f;
        enemy.burstCount = 4;
        enemy.bulletSpeed = 8.5f;
        enemy.bulletSortingOrder = bulletSortingOrder;
        enemy.bulletPrefab = bulletPrefab;
        enemy.explosionEffect = enemyExplosionEffect;

        AttachEngineFlame(fighter.transform);
    }

    void AttachEngineFlame(Transform fighter)
    {
        GameObject flame = new GameObject("EnemyEngineFlame");
        flame.transform.SetParent(fighter, false);
        flame.name = "EnemyEngineFlame";
        flame.transform.localPosition = Vector3.up * 0.24f;
        flame.transform.localRotation = Quaternion.identity;
        flame.transform.localScale = new Vector3(0.2f, 0.32f, 1f);

        SpriteRenderer renderer = flame.AddComponent<SpriteRenderer>();
        renderer.sprite = engineFlameSprite;
        renderer.color = new Color(0.45f, 0.85f, 1f, 0.9f);
        renderer.sortingOrder = fighterSortingOrder - 1;
    }

    void ShowWarning(Vector3 position, Vector3 scale)
    {
        GameObject marker = new GameObject("EnemyWarning");
        marker.transform.position = position;
        marker.transform.localScale = scale;

        SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
        renderer.sprite = warningSprite;
        renderer.color = new Color(1f, 0.1f, 0.08f, 0.65f);
        renderer.sortingOrder = fighterSortingOrder + 1;

        Destroy(marker, warningDuration);
    }

    Bounds2D GetBounds()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return new Bounds2D(-8f, 8f, -5f, 5f);
        }

        float height = mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;
        Vector3 position = mainCamera.transform.position;
        return new Bounds2D(position.x - width, position.x + width, position.y - height, position.y + height);
    }

    Sprite CreateMarkerSprite()
    {
        Texture2D texture = new Texture2D(8, 8);
        for (int y = 0; y < texture.height; y++)
        {
            for (int x = 0; x < texture.width; x++)
            {
                texture.SetPixel(x, y, Color.white);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 32f);
    }

    Sprite CreateEngineFlameSprite()
    {
        const int width = 16;
        const int height = 24;
        Texture2D texture = new Texture2D(width, height);
        texture.filterMode = FilterMode.Point;

        Vector2 baseCenter = new Vector2((width - 1) * 0.5f, height - 2f);
        for (int y = 0; y < height; y++)
        {
            float progress = y / (float)(height - 1);
            float radius = Mathf.Lerp(2f, 7f, progress);

            for (int x = 0; x < width; x++)
            {
                float distance = Mathf.Abs(x - baseCenter.x);
                Color color = Color.clear;

                if (distance <= radius && y > 1)
                {
                    float alpha = Mathf.Lerp(0.15f, 0.95f, progress);
                    color = new Color(0.2f, 0.75f, 1f, alpha);
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.85f), 32f);
    }

    private struct Bounds2D
    {
        public readonly float left;
        public readonly float right;
        public readonly float bottom;
        public readonly float top;

        public Bounds2D(float left, float right, float bottom, float top)
        {
            this.left = left;
            this.right = right;
            this.bottom = bottom;
            this.top = top;
        }
    }
}
