using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public Sprite[] asteroidSprites;

    [Header("Spawn Settings")]
    public float spawnRate = 1.5f;
    public float minimumSpawnRate = 0.75f;
    public float difficultyRampStart = 0.2f;
    public float spawnYPosition = 7f;
    public float xMin = -8f;
    public float xMax = 8f;
    public float startDelay = 4f; // Wait 4 seconds before the FIRST asteroid

    [Header("Asteroid Variety")]
    public float asteroidScaleMin = 1.2f;
    public float asteroidScaleMax = 1.75f;

    [Header("Debris Settings")]
    public Sprite[] debrisSprites;
    public float debrisSpawnChance = 0.45f;
    public int maxDebrisPerBurst = 2;
    public float debrisScaleMin = 0.35f;
    public float debrisScaleMax = 0.85f;
    public float debrisSpeedMin = 1.5f;
    public float debrisSpeedMax = 3f;
    public int debrisSortingOrder = -1;

    private float nextSpawnTime;
    private GameManager gameManager;

    void Start()
    {
        // THIS is the missing piece! 
        // It tells the game to wait for the startDelay before dropping the first rock.
        gameManager = FindObjectOfType<GameManager>();
        nextSpawnTime = Time.time + startDelay;
    }

    void Update()
    {
        if (Time.time > nextSpawnTime)
        {
            nextSpawnTime = Time.time + GetCurrentSpawnRate();
            SpawnAsteroid();
            TrySpawnDebris();
        }
    }

    float GetCurrentSpawnRate()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }

        if (gameManager == null)
        {
            return spawnRate;
        }

        float ramp = Mathf.InverseLerp(difficultyRampStart, 1f, gameManager.CurrentLevelProgress);
        return Mathf.Lerp(spawnRate, minimumSpawnRate, ramp);
    }

    void SpawnAsteroid()
    {
        float randomX = Random.Range(xMin, xMax);
        Vector3 spawnPos = new Vector3(randomX, spawnYPosition, 0);
        GameObject asteroidObject = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
        Asteroid asteroid = asteroidObject.GetComponent<Asteroid>();

        if (asteroid != null)
        {
            Sprite randomSprite = GetRandomSprite(asteroidSprites);
            float randomScale = Random.Range(asteroidScaleMin, asteroidScaleMax);
            asteroid.ConfigureAppearance(randomSprite, randomScale);
        }
    }

    void TrySpawnDebris()
    {
        if (debrisSprites == null || debrisSprites.Length == 0 || Random.value > debrisSpawnChance)
        {
            return;
        }

        int debrisCount = Random.Range(1, maxDebrisPerBurst + 1);
        for (int i = 0; i < debrisCount; i++)
        {
            SpawnDebris();
        }
    }

    void SpawnDebris()
    {
        Sprite debrisSprite = GetRandomSprite(debrisSprites);
        if (debrisSprite == null)
        {
            return;
        }

        float randomX = Random.Range(xMin, xMax);
        float randomY = spawnYPosition + Random.Range(-1.2f, 1.2f);
        GameObject debrisObject = new GameObject("Debris");
        SpriteRenderer spriteRenderer = debrisObject.AddComponent<SpriteRenderer>();
        DebrisDrift debrisDrift = debrisObject.AddComponent<DebrisDrift>();
        float randomScale = Random.Range(debrisScaleMin, debrisScaleMax);
        float randomSpeed = Random.Range(debrisSpeedMin, debrisSpeedMax);
        float randomSpin = Random.Range(-120f, 120f);

        debrisDrift.Initialize(debrisSprite, new Vector3(randomX, randomY, 0f), randomScale, randomSpeed, randomSpin, debrisSortingOrder);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.9f);
        }
    }

    Sprite GetRandomSprite(Sprite[] spriteOptions)
    {
        if (spriteOptions == null || spriteOptions.Length == 0)
        {
            return null;
        }

        return spriteOptions[Random.Range(0, spriteOptions.Length)];
    }
}
