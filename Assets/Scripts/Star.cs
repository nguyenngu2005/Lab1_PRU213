using UnityEngine;

/// <summary>
/// Moves a collectible star downward and removes it when it leaves the play area.
/// </summary>
public class Star : MonoBehaviour
{
    public float fallSpeed = 3f;
    public float bottomLimit = -40f;

    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < bottomLimit)
        {
            Destroy(gameObject);
        }
    }
}
