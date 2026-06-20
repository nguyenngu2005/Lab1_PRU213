using UnityEngine;

/// <summary>
/// A rare collectible that protects the player from one asteroid hit.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class ShieldPowerUp : MonoBehaviour
{
    public float fallSpeed = 2.6f;
    public float bottomLimit = -8f;
    public float radius = 0.42f;
    public float rotationSpeed = 110f;

    private void Awake()
    {
        ConfigureCollider();
        CreateRingVisual();
    }

    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (transform.position.y < bottomLimit)
        {
            Destroy(gameObject);
        }
    }

    private void ConfigureCollider()
    {
        CircleCollider2D shieldCollider = GetComponent<CircleCollider2D>();
        shieldCollider.isTrigger = true;
        shieldCollider.radius = radius;
    }

    private void CreateRingVisual()
    {
        LineRenderer ring = gameObject.AddComponent<LineRenderer>();
        ring.useWorldSpace = false;
        ring.loop = true;
        ring.positionCount = 48;
        ring.startWidth = 0.06f;
        ring.endWidth = 0.06f;
        ring.sortingOrder = 18;
        ring.material = new Material(Shader.Find("Sprites/Default"));
        ring.startColor = new Color(0.2f, 0.95f, 1f, 1f);
        ring.endColor = new Color(0.9f, 1f, 1f, 1f);

        for (int i = 0; i < ring.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / ring.positionCount;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
        }
    }
}
