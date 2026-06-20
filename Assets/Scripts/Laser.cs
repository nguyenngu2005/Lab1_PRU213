using UnityEngine;

/// <summary>
/// Moves a laser shot upward and destroys asteroids on trigger collision.
/// </summary>
public class Laser : MonoBehaviour
{
    public float speed = 8f;

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
