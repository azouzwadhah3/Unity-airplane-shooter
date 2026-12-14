using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
    public GameObject shoot_effect; // The muzzle flash
    public GameObject hit_effect;   // The explosion when it hits an alien
    public GameObject firing_ship;  // The player (assigned automatically via code)

    public float speed = 20f;       // Added this so the bullet actually moves!

    void Start()
    {
        // 1. Spawn muzzle flash
        GameObject obj = Instantiate(shoot_effect, transform.position, Quaternion.identity);

        // 2. Attach the flash to the ship so it follows the nose for a moment
        if (firing_ship != null)
        {
            obj.transform.parent = firing_ship.transform;
        }

        // 3. Bullet despawns after 5 seconds if it hits nothing
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        // 4. Move the bullet forward (Up)
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        EnemyFighter enemyFighter = col.GetComponentInParent<EnemyFighter>();
        if (enemyFighter != null)
        {
            enemyFighter.HitByPlayerProjectile(gameObject);
            return;
        }

        if (col.GetComponent<EnemyBullet>() != null)
        {
            return;
        }

        // 5. Collision logic
        if (col.gameObject != firing_ship && col.gameObject.tag != "Projectile")
        {
            if (hit_effect != null)
            {
                Instantiate(hit_effect, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
