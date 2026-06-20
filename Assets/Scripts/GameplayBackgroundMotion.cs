using UnityEngine;

/// <summary>
/// Adds a subtle moving-space feel to the gameplay background.
/// </summary>
public class GameplayBackgroundMotion : MonoBehaviour
{
    public Vector2 driftAmplitude = new Vector2(1.2f, 0.75f);
    public Vector2 driftSpeed = new Vector2(0.42f, 0.3f);
    public float baseScaleMultiplier = 1.09f;
    public float scalePulse = 0.018f;
    public float rotationAmplitude = 0.35f;
    public float rotationSpeed = 0.18f;

    private Vector3 startLocalPosition;
    private Vector3 startLocalScale;
    private Quaternion startLocalRotation;
    private float phase;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        startLocalScale = transform.localScale * baseScaleMultiplier;
        startLocalRotation = transform.localRotation;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float time = Time.time + phase;
        Vector3 offset = new Vector3(
            Mathf.Sin(time * driftSpeed.x) * driftAmplitude.x,
            Mathf.Cos(time * driftSpeed.y) * driftAmplitude.y,
            0f);

        float pulse = 1f + Mathf.Sin(time * 0.12f) * scalePulse;
        float rotation = Mathf.Sin(time * rotationSpeed) * rotationAmplitude;
        transform.localPosition = startLocalPosition + offset;
        transform.localScale = startLocalScale * pulse;
        transform.localRotation = startLocalRotation * Quaternion.Euler(0f, 0f, rotation);
    }
}
