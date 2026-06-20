using UnityEngine;

/// <summary>
/// Destroys a falling object after it passes the lower boundary.
/// </summary>
public class DestroyOutOfBounds : MonoBehaviour
{
    public float lowerBound = -40f;

    private void Update()
    {
        if (transform.position.y < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}
