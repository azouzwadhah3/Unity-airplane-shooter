using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [Header("Scroll Settings")]
    public float scrollSpeed = 0.5f;

    // We use a private variable to store the material
    private Material backgroundMaterial;
    private Vector2 offset;

    void Start()
    {
        // Get the material from the Renderer component
        backgroundMaterial = GetComponent<Renderer>().material;
    }

    void Update()
    {
        // 1. Calculate the new offset based on time
        // We move the Y value for vertical scrolling (flying forward)
        offset.y += scrollSpeed * Time.deltaTime;

        // 2. Apply the offset to the texture
        backgroundMaterial.mainTextureOffset = offset;
    }
}