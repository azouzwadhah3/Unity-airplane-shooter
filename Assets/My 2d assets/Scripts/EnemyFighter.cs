using System.Collections;
using UnityEngine;

public class EnemyFighter : MonoBehaviour
{
    public Vector3 velocity = Vector3.down * 4f;
    public float rotationSpeed = 0f;
    public float fireDelay = 0.5f;
    public float fireInterval = 0.35f;
    public int burstCount = 3;
    public float bulletSpeed = 7f;
    public int scoreValue = 3;
    public int bulletSortingOrder = 4;
    public GameObject bulletPrefab;
    public UnityEngine.Object explosionEffect;

    private Camera mainCamera;
    private static Sprite enemyBulletSprite;
    private bool isDestroyed;
    void Start()
    {
        mainCamera = Camera.main;
        StartCoroutine(FireBurst());
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (IsOffscreen())
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Projectile"))
        {
            HitByPlayerProjectile(col.gameObject);
        }
        else if (col.CompareTag("Player"))
        {
            GameManager manager = FindObjectOfType<GameManager>();
            if (manager != null)
            {
                manager.DamagePlayer();
            }

            Explode();
        }
    }

    public void HitByPlayerProjectile(GameObject projectile)
    {
        if (isDestroyed)
        {
            return;
        }

        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.AddScore(scoreValue);
        }

        if (projectile != null)
        {
            Destroy(projectile);
        }

        Explode();
    }

    void Explode()
    {
        if (isDestroyed)
        {
            return;
        }

        isDestroyed = true;

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    IEnumerator FireBurst()
    {
        yield return new WaitForSeconds(fireDelay);

        for (int i = 0; i < burstCount; i++)
        {
            SpawnBullet();
            yield return new WaitForSeconds(fireInterval);
        }
    }

    void SpawnBullet()
    {
        GameObject bullet = CreateBulletObject();
        bullet.name = "EnemyFireball";
        Vector3 bulletPosition = transform.position + Vector3.down * 0.35f;
        bullet.transform.position = new Vector3(bulletPosition.x, bulletPosition.y, -2f);
        bullet.transform.rotation = Quaternion.identity;
        bullet.transform.localScale = Vector3.one * 1.2f;

        SpriteRenderer renderer = bullet.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = bullet.AddComponent<SpriteRenderer>();
        }

        if (renderer.sprite == null)
        {
            renderer.sprite = GetEnemyBulletSprite();
            renderer.color = new Color(1f, 0.18f, 0.05f, 1f);
        }
        else
        {
            renderer.color = Color.white;
        }

        renderer.sortingOrder = bulletSortingOrder;

        CircleCollider2D collider = bullet.GetComponent<CircleCollider2D>();
        if (collider == null)
        {
            collider = bullet.AddComponent<CircleCollider2D>();
        }

        collider.isTrigger = true;
        collider.radius = 0.18f;

        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        if (rigidbody != null)
        {
            rigidbody.gravityScale = 0f;
            rigidbody.velocity = Vector2.zero;
            rigidbody.angularVelocity = 0f;
        }

        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
        if (enemyBullet == null)
        {
            enemyBullet = bullet.AddComponent<EnemyBullet>();
        }

        enemyBullet.velocity = Vector3.down * bulletSpeed;
    }

    GameObject CreateBulletObject()
    {
        if (bulletPrefab == null)
        {
            return new GameObject("EnemyBullet");
        }

        UnityEngine.Object instance = Instantiate((UnityEngine.Object)bulletPrefab);
        GameObject bullet = instance as GameObject;
        if (bullet != null)
        {
            return bullet;
        }

        Component component = instance as Component;
        if (component != null)
        {
            return component.gameObject;
        }

        Destroy(instance);
        return new GameObject("EnemyBullet");
    }

    static Sprite GetEnemyBulletSprite()
    {
        if (enemyBulletSprite != null)
        {
            return enemyBulletSprite;
        }

        const int size = 32;
        Texture2D texture = new Texture2D(size, size);
        texture.filterMode = FilterMode.Point;

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                Color color = Color.clear;

                if (distance <= 5f)
                {
                    color = Color.white;
                }
                else if (distance <= 10f)
                {
                    color = new Color(1f, 0.95f, 0.1f, 1f);
                }
                else if (distance <= 13f)
                {
                    color = new Color(1f, 0.16f, 0.04f, 0.85f);
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        enemyBulletSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 32f);
        return enemyBulletSprite;
    }

    bool IsOffscreen()
    {
        if (mainCamera == null)
        {
            return Mathf.Abs(transform.position.x) > 14f || Mathf.Abs(transform.position.y) > 10f;
        }

        float height = mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;
        Vector3 cameraPosition = mainCamera.transform.position;
        return transform.position.x < cameraPosition.x - width - 2f ||
               transform.position.x > cameraPosition.x + width + 2f ||
               transform.position.y < cameraPosition.y - height - 2f ||
               transform.position.y > cameraPosition.y + height + 2f;
    }

}
