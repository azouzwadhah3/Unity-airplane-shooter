using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AnimatedLogo : MonoBehaviour
{
    [SerializeField] private string resourcesFolder = "AnimatedLogo";
    [SerializeField] private float framesPerSecond = 12f;

    private Image logoImage;
    private Sprite[] frames;
    private float frameTimer;
    private int frameIndex;

    private void Awake()
    {
        logoImage = GetComponent<Image>();
        LoadFrames();
        ShowFrame(0);
    }

    private void OnEnable()
    {
        frameTimer = 0f;
        frameIndex = 0;
        ShowFrame(0);
    }

    private void Update()
    {
        if (frames == null || frames.Length <= 1 || framesPerSecond <= 0f)
        {
            return;
        }

        frameTimer += Time.unscaledDeltaTime * framesPerSecond;
        while (frameTimer >= 1f)
        {
            frameTimer -= 1f;
            frameIndex = (frameIndex + 1) % frames.Length;
            ShowFrame(frameIndex);
        }
    }

    private void LoadFrames()
    {
        if (frames != null)
        {
            return;
        }

        Texture2D[] textures = Resources.LoadAll<Texture2D>(resourcesFolder);
        Array.Sort(textures, (left, right) => string.CompareOrdinal(left.name, right.name));

        frames = new Sprite[textures.Length];
        for (int i = 0; i < textures.Length; i++)
        {
            Texture2D texture = textures[i];
            frames[i] = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            frames[i].name = texture.name;
        }
    }

    private void ShowFrame(int index)
    {
        if (logoImage == null || frames == null || frames.Length == 0)
        {
            return;
        }

        logoImage.sprite = frames[Mathf.Clamp(index, 0, frames.Length - 1)];
    }
}
