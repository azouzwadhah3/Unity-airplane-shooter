using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Vector3 velocity = Vector3.down * 7f;
    public float lifetime = 5f;

    private float age;

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        age += Time.deltaTime;

        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            GameManager manager = FindObjectOfType<GameManager>();
            if (manager != null)
            {
                manager.DamagePlayer();
            }

            Destroy(gameObject);
        }
    }
}
