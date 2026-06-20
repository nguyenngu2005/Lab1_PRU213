using UnityEngine;

/// <summary>
/// Moves an asteroid with randomized speed, sideways drift, and rotation.
/// </summary>
public class Asteroid : MonoBehaviour
{
    private float moveSpeed;
    private float horizontalDrift;
    private float rotationSpeed;

    private void Start()
    {
        moveSpeed = Random.Range(2f, 5f);
        horizontalDrift = Random.Range(-1.5f, 1.5f);
        rotationSpeed = Random.Range(-180f, 180f);
    }

    private void Update()
    {
        Vector3 movement = new Vector3(horizontalDrift, -moveSpeed, 0f);
        transform.Translate(movement * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        if (transform.position.y < -6f || Mathf.Abs(transform.position.x) > 12f)
        {
            Destroy(gameObject);
        }
    }
}
