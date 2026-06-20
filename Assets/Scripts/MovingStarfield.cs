using UnityEngine;

/// <summary>
/// Creates a lightweight field of small stars that scrolls over the background.
/// </summary>
public class MovingStarfield : MonoBehaviour
{
    public int starCount = 95;
    public float xLimit = 11.5f;
    public float topY = 6.2f;
    public float bottomY = -6.4f;
    public Vector2 speedRange = new Vector2(0.35f, 1.15f);
    public Vector2 sizeRange = new Vector2(0.018f, 0.055f);

    private static Sprite starSprite;
    private Transform[] stars;
    private SpriteRenderer[] renderers;
    private float[] speeds;
    private float[] phases;

    private void Awake()
    {
        EnsureStarSprite();

        stars = new Transform[starCount];
        renderers = new SpriteRenderer[starCount];
        speeds = new float[starCount];
        phases = new float[starCount];

        for (int i = 0; i < starCount; i++)
        {
            CreateStar(i, Random.Range(-xLimit, xLimit), Random.Range(bottomY, topY));
        }
    }

    private void Update()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            Transform star = stars[i];
            Vector3 position = star.position;
            position.y -= speeds[i] * Time.deltaTime;

            if (position.y < bottomY)
            {
                position.y = topY;
                position.x = Random.Range(-xLimit, xLimit);
            }

            star.position = position;

            Color color = renderers[i].color;
            color.a = 0.35f + Mathf.Sin(Time.time * 2.2f + phases[i]) * 0.25f;
            renderers[i].color = color;
        }
    }

    private void CreateStar(int index, float x, float y)
    {
        GameObject star = new GameObject("Moving Star");
        star.transform.SetParent(transform, false);
        star.transform.position = new Vector3(x, y, 0f);

        float size = Random.Range(sizeRange.x, sizeRange.y);
        star.transform.localScale = new Vector3(size, size, 1f);

        SpriteRenderer spriteRenderer = star.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = starSprite;
        spriteRenderer.sortingOrder = -9;
        spriteRenderer.color = Random.value > 0.18f
            ? new Color(0.85f, 0.95f, 1f, Random.Range(0.35f, 0.8f))
            : new Color(0.25f, 0.85f, 1f, Random.Range(0.35f, 0.75f));

        stars[index] = star.transform;
        renderers[index] = spriteRenderer;
        speeds[index] = Random.Range(speedRange.x, speedRange.y);
        phases[index] = Random.Range(0f, Mathf.PI * 2f);
    }

    private static void EnsureStarSprite()
    {
        if (starSprite != null)
        {
            return;
        }

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.hideFlags = HideFlags.HideAndDontSave;

        starSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        starSprite.hideFlags = HideFlags.HideAndDontSave;
    }
}
