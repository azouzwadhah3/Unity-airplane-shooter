using UnityEngine;

public class DebrisDrift : MonoBehaviour
{
    public float offscreenPadding = 1f;

    private float fallSpeed;
    private float rotationSpeed;
    private float destroyYPosition = -10f;
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        mainCamera = Camera.main;
        destroyYPosition = ResolveDestroyYPosition();
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (transform.position.y < destroyYPosition)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(Sprite debrisSprite, Vector3 startPosition, float scaleMultiplier, float moveSpeed, float spinSpeed, int sortingOrder)
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        transform.position = startPosition;
        transform.localScale = Vector3.one * scaleMultiplier;
        fallSpeed = moveSpeed;
        rotationSpeed = spinSpeed;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = debrisSprite;
            spriteRenderer.sortingOrder = sortingOrder;
        }

        mainCamera = Camera.main;
        destroyYPosition = ResolveDestroyYPosition();
    }

    float ResolveDestroyYPosition()
    {
        if (mainCamera == null)
        {
            return -10f;
        }

        float halfHeight = 0.5f;
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            halfHeight = spriteRenderer.bounds.extents.y;
        }

        float bottomEdge = mainCamera.transform.position.y - mainCamera.orthographicSize;
        return bottomEdge - halfHeight - offscreenPadding;
    }
}
