using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;
    public float introSpeed = 5f;
    private bool canControl = false;

    [Header("Missile Settings")]
    public GameObject missile; // Your Projectile Prefab
    public Transform missilespawnposition;
    public float destroyTime = 5f;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;

    [Header("Screen Boundaries & Intro")]
    public Vector3 introTargetPosition = new Vector3(0, -3, 0);
    public float xMin = -9f, xMax = 9f;
    public float yMin = -5f, yMax = 5f;

    [Header("Damage Feedback")]
    public float flashDuration = 0.45f;
    public float flashInterval = 0.08f;

    private SpriteRenderer[] spriteRenderers;
    private Coroutine flashCoroutine;

    void Start()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        transform.position = new Vector3(0, -10, 0);
    }

    void Update()
    {
        if (!canControl)
        {
            PlayIntro();
        }
        else
        {
            PlayerMovement();
            PlayerShoot();
        }
    }

    void PlayIntro()
    {
        transform.position = Vector3.MoveTowards(transform.position, introTargetPosition, introSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, introTargetPosition) < 0.1f)
        {
            canControl = true;
        }
    }

    void PlayerMovement()
    {
        float xInput = Input.GetAxis("Horizontal");
        float yInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(xInput, yInput, 0);

        transform.Translate(movement * speed * Time.deltaTime);

        Vector3 currentPosition = transform.position;
        currentPosition.x = Mathf.Clamp(currentPosition.x, xMin, xMax);
        currentPosition.y = Mathf.Clamp(currentPosition.y, yMin, yMax);
        transform.position = currentPosition;
    }

    void PlayerShoot()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time > nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            // 1. Spawn the missile
            GameObject newMissile = Instantiate(missile, missilespawnposition.position, Quaternion.identity);

            // 2. THE CONNECTION: Tell the Projectile script who the 'firing_ship' is
            // This ensures the OnTriggerEnter2D doesn't destroy the bullet against the player
            Projectile projectileScript = newMissile.GetComponent<Projectile>();
            if (projectileScript != null)
            {
                projectileScript.firing_ship = this.gameObject;
            }

            // 3. Clean up
            Destroy(newMissile, destroyTime);
        }
    }

    public void FlashOnHit()
    {
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            SetSpritesVisible(true);
        }

        flashCoroutine = StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < flashDuration)
        {
            visible = !visible;
            SetSpritesVisible(visible);
            elapsed += flashInterval;
            yield return new WaitForSeconds(flashInterval);
        }

        SetSpritesVisible(true);
        flashCoroutine = null;
    }

    void SetSpritesVisible(bool visible)
    {
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = visible;
            }
        }
    }
}
