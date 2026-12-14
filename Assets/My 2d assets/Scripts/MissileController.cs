using UnityEngine;

public class Missile : MonoBehaviour
{
    // Variable names cannot have spaces
    public float missileSpeed = 25f;

    void Start()
    {
        PlayDetachedLaunchSound();
    }

    void Update()
    {
        // Translate needs a direction (Vector3.up) multiplied by speed and time
        // Since it's an airplane game, 'up' or 'right' depends on your sprite
        transform.Translate(Vector3.up * missileSpeed * Time.deltaTime);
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
    }

    void PlayDetachedLaunchSound()
    {
        AudioSource source = GetComponent<AudioSource>();
        if (source == null || source.clip == null)
        {
            return;
        }

        source.Stop();

        GameObject audioObject = new GameObject("MissileLaunchAudio");
        audioObject.transform.position = transform.position;

        AudioSource detachedSource = audioObject.AddComponent<AudioSource>();
        detachedSource.clip = source.clip;
        detachedSource.outputAudioMixerGroup = source.outputAudioMixerGroup;
        detachedSource.volume = source.volume;
        detachedSource.pitch = source.pitch;
        detachedSource.loop = false;
        detachedSource.spatialBlend = 0f;
        detachedSource.panStereo = 0f;
        detachedSource.Play();

        float clipDuration = detachedSource.clip.length;
        float adjustedDuration = detachedSource.pitch != 0f ? clipDuration / Mathf.Abs(detachedSource.pitch) : clipDuration;
        Destroy(audioObject, adjustedDuration + 0.1f);
    }
}
