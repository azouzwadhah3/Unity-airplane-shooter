using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minSpeed = 3f;
    public float maxSpeed = 7f;
    private float speed;

    public float maxRotationSpeed = 100f;
    private float rotationSpeed;

    [Header("Cleanup Settings")]
    public float offscreenPadding = 1.5f;

    [Header("Effects")]
    public GameObject explosionEffect;
    public GameObject playerExplosionEffect; // <--- Make sure this line is here!

    private Camera mainCamera;
    private float destroyYPosition = -10f;
    private float visualHalfHeight;
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Vector3 baseScale;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        baseScale = transform.localScale;
    }

    void Start()
    {
        speed = Random.Range(minSpeed, maxSpeed);
        rotationSpeed = Random.Range(-maxRotationSpeed, maxRotationSpeed);
        mainCamera = Camera.main;
        UpdateColliderSize();
        visualHalfHeight = GetVisualHalfHeight();
        destroyYPosition = ResolveDestroyYPosition();
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        if (transform.position.y < destroyYPosition)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // 1. If hit by a Missile
        if (col.gameObject.CompareTag("Projectile"))
        {
            // --- THIS WAS THE MISSING PART! ---
            // Find the ScoreManager and add 10 points
            ScoreManager sm = FindObjectOfType<ScoreManager>();
            if (sm != null)
            {
                sm.AddScore(1);
            }
            // ----------------------------------

            Explode(); // Destroy asteroid and play effect
            Destroy(col.gameObject); // Destroys the missile
        }
        // 2. If crashing into the Player
        else if (col.gameObject.CompareTag("Player"))
        {
            Explode();

            GameManager manager = FindObjectOfType<GameManager>();
            if (manager != null)
            {
                manager.DamagePlayer();
            }
        }
    }

    void Explode()
    {
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    public void ConfigureAppearance(Sprite selectedSprite, float scaleMultiplier)
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (selectedSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = selectedSprite;
        }

        transform.localScale = baseScale * scaleMultiplier;
        UpdateColliderSize();
        visualHalfHeight = GetVisualHalfHeight();
        destroyYPosition = ResolveDestroyYPosition();
    }

    float ResolveDestroyYPosition()
    {
        if (mainCamera == null)
        {
            return -10f;
        }

        float bottomEdge = mainCamera.transform.position.y - mainCamera.orthographicSize;
        return bottomEdge - visualHalfHeight - offscreenPadding;
    }

    float GetVisualHalfHeight()
    {
        if (spriteRenderer != null)
        {
            return spriteRenderer.bounds.extents.y;
        }

        CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();
        if (circleCollider != null)
        {
            return circleCollider.radius * Mathf.Abs(transform.lossyScale.y);
        }

        return 0.5f;
    }

    void UpdateColliderSize()
    {
        if (circleCollider == null || spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return;
        }

        Vector2 spriteExtents = spriteRenderer.sprite.bounds.extents;
        circleCollider.offset = Vector2.zero;
        circleCollider.radius = Mathf.Max(spriteExtents.x, spriteExtents.y) * 0.9f;
    }
}
