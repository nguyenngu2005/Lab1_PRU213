using System.Collections;
using UnityEngine;

/// <summary>
/// Controls spaceship movement, shooting, and trigger collisions with stars and asteroids.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Screen Boundaries")]
    public float xRange = 2.5f;
    public float yMin = -4.5f;
    public float yMax = 1f;

    [Header("Shooting")]
    public GameObject laserPrefab;
    public Transform firePoint;

    [Header("Weapon Heat")]
    public float heatPerShot = 0.08f;
    public float heatCooldownRate = 0.22f;
    public float overheatThreshold = 0.65f;
    public float baseFireCooldown = 0.18f;
    public float overheatedFireCooldown = 0.65f;

    [Header("Shield")]
    public bool hasShield;
    public float shieldRadiusX = 1.55f;
    public float shieldRadiusY = 1.8f;
    public float shieldYOffset = -0.05f;
    public float shieldDuration = 10f;
    public float shieldBreakDuration = 0.5f;

    private LineRenderer shieldVisual;
    private Transform shieldVisualTransform;
    private SpriteRenderer shipRenderer;
    private ParticleSystem overheatParticles;
    private Color baseShipColor = Color.white;
    private float weaponHeat;
    private float nextFireTime;
    private Coroutine shieldDurationCoroutine;
    private Coroutine shieldBreakCoroutine;
    private float shieldExpiresAt;
    private bool shieldIsBreaking;

    private void Awake()
    {
        shipRenderer = GetComponent<SpriteRenderer>();
        if (shipRenderer != null)
        {
            baseShipColor = shipRenderer.color;
        }

        CreateShieldVisual();
        CreateOverheatParticles();
        SetShieldVisual(false);
    }

    private void Update()
    {
        MovePlayer();

        if (Input.GetKey(KeyCode.Space))
        {
            TryShoot();
        }

        AnimateActiveShield();
        CoolWeaponHeat();
        AnimateOverheatEffect();
        PublishHeatUI();
    }

    private void MovePlayer()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0f);
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -xRange, xRange);
        float clampedY = Mathf.Clamp(transform.position.y, yMin, yMax);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    private void TryShoot()
    {
        if (Time.time < nextFireTime)
        {
            return;
        }

        Shoot();
        nextFireTime = Time.time + GetFireCooldown();
    }

    private void Shoot()
    {
        if (laserPrefab != null && firePoint != null)
        {
            weaponHeat = Mathf.Clamp01(weaponHeat + heatPerShot);
            Instantiate(laserPrefab, firePoint.position, Quaternion.identity);

            if (IsOverheated())
            {
                GameEffects.SpawnOverheatPuff(firePoint.position);
            }

            SoundManager.PlayLaser();
            PublishHeatUI();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ShieldPowerUp shieldPowerUp = collision.GetComponent<ShieldPowerUp>();
        if (shieldPowerUp != null)
        {
            ActivateShield();
            Destroy(collision.gameObject);
            return;
        }

        if (collision.CompareTag("Star"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore(10);
            }

            SoundManager.PlayStar();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Asteroid"))
        {
            Destroy(collision.gameObject);

            if (hasShield)
            {
                ConsumeShield();
                return;
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }

            Collider2D playerCollider = GetComponent<Collider2D>();
            if (playerCollider != null)
            {
                playerCollider.enabled = false;
            }

            if (GameManager.instance != null)
            {
                GameManager.instance.SubtractScore(10);
                GameManager.instance.GameOver(transform.position);
            }

            enabled = false;
        }
    }

    private void ActivateShield()
    {
        hasShield = true;
        shieldIsBreaking = false;

        if (shieldBreakCoroutine != null)
        {
            StopCoroutine(shieldBreakCoroutine);
            shieldBreakCoroutine = null;
        }

        if (shieldDurationCoroutine != null)
        {
            StopCoroutine(shieldDurationCoroutine);
        }

        shieldExpiresAt = Time.time + shieldDuration;
        shieldDurationCoroutine = StartCoroutine(ExpireShieldAfterDelay());

        ResetShieldVisual();
        SetShieldVisual(true);
        SoundManager.PlayShield();
        GameEffects.SpawnShieldBurst(transform.position);
    }

    private void ConsumeShield()
    {
        BeginShieldDisappear();
    }

    private IEnumerator ExpireShieldAfterDelay()
    {
        yield return new WaitForSeconds(shieldDuration);
        shieldDurationCoroutine = null;

        if (hasShield)
        {
            BeginShieldDisappear();
        }
    }

    private void BeginShieldDisappear()
    {
        hasShield = false;

        if (shieldDurationCoroutine != null)
        {
            StopCoroutine(shieldDurationCoroutine);
            shieldDurationCoroutine = null;
        }

        if (shieldBreakCoroutine != null)
        {
            StopCoroutine(shieldBreakCoroutine);
        }

        shieldBreakCoroutine = StartCoroutine(PlayShieldBreakEffect());
    }

    private IEnumerator PlayShieldBreakEffect()
    {
        shieldIsBreaking = true;
        SoundManager.PlayShield();
        GameEffects.SpawnShieldBurst(transform.position);
        GameEffects.SpawnShieldDisappear(transform.position);

        if (shieldVisual == null)
        {
            shieldIsBreaking = false;
            shieldBreakCoroutine = null;
            yield break;
        }

        SetShieldVisual(true);
        shieldExpiresAt = 0f;

        float elapsed = 0f;
        while (elapsed < shieldBreakDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / shieldBreakDuration);
            float eased = 1f - Mathf.Pow(1f - progress, 2f);
            float alpha = Mathf.Lerp(0.9f, 0f, eased);
            float width = Mathf.Lerp(0.09f, 0.015f, eased);
            float scale = Mathf.Lerp(1f, 1.28f, eased);

            shieldVisual.startWidth = width;
            shieldVisual.endWidth = width;
            SetShieldColor(alpha);

            if (shieldVisualTransform != null)
            {
                shieldVisualTransform.localScale = Vector3.one * scale;
                shieldVisualTransform.localRotation = Quaternion.Euler(0f, 0f, eased * 80f);
            }

            yield return null;
        }

        SetShieldVisual(false);
        ResetShieldVisual();
        shieldIsBreaking = false;
        shieldBreakCoroutine = null;
    }

    private void CreateShieldVisual()
    {
        GameObject visualObject = new GameObject("Shield Visual");
        visualObject.transform.SetParent(transform, false);
        visualObject.transform.localPosition = new Vector3(0f, shieldYOffset, 0f);
        shieldVisualTransform = visualObject.transform;

        shieldVisual = visualObject.AddComponent<LineRenderer>();
        shieldVisual.useWorldSpace = false;
        shieldVisual.loop = true;
        shieldVisual.positionCount = 96;
        shieldVisual.startWidth = 0.09f;
        shieldVisual.endWidth = 0.09f;
        shieldVisual.sortingOrder = 20;
        shieldVisual.material = new Material(Shader.Find("Sprites/Default"));
        SetShieldColor(0.9f);

        FitShieldToShipSprite();
        for (int i = 0; i < shieldVisual.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / shieldVisual.positionCount;
            shieldVisual.SetPosition(i, new Vector3(Mathf.Cos(angle) * shieldRadiusX, Mathf.Sin(angle) * shieldRadiusY, 0f));
        }
    }

    private void AnimateActiveShield()
    {
        if (!hasShield || shieldIsBreaking || shieldVisual == null || shieldVisualTransform == null || !shieldVisual.enabled)
        {
            return;
        }

        float secondsRemaining = Mathf.Max(0f, shieldExpiresAt - Time.time);
        float expiryUrgency = secondsRemaining < 2f ? 1f - (secondsRemaining / 2f) : 0f;
        float pulseSpeed = Mathf.Lerp(4.5f, 9f, expiryUrgency);
        float alphaSpeed = Mathf.Lerp(6f, 12f, expiryUrgency);
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * Mathf.Lerp(0.035f, 0.07f, expiryUrgency);
        float alpha = 0.72f + Mathf.Sin(Time.time * alphaSpeed) * Mathf.Lerp(0.18f, 0.28f, expiryUrgency);
        shieldVisualTransform.localScale = Vector3.one * pulse;
        shieldVisualTransform.localRotation = Quaternion.Euler(0f, 0f, Time.time * 18f);
        SetShieldColor(alpha);
    }

    private void CoolWeaponHeat()
    {
        if (weaponHeat <= 0f)
        {
            return;
        }

        weaponHeat = Mathf.Max(0f, weaponHeat - heatCooldownRate * Time.deltaTime);
    }

    private float GetFireCooldown()
    {
        if (!IsOverheated())
        {
            return baseFireCooldown;
        }

        float overheatAmount = Mathf.InverseLerp(overheatThreshold, 1f, weaponHeat);
        return Mathf.Lerp(baseFireCooldown, overheatedFireCooldown, overheatAmount);
    }

    private bool IsOverheated()
    {
        return weaponHeat >= overheatThreshold;
    }

    private void AnimateOverheatEffect()
    {
        bool overheated = IsOverheated();

        if (shipRenderer != null)
        {
            float warningAmount = Mathf.InverseLerp(overheatThreshold * 0.55f, 1f, weaponHeat);
            float pulse = overheated ? 0.5f + Mathf.Sin(Time.time * 14f) * 0.22f : warningAmount * 0.35f;
            Color heatColor = new Color(1f, 0.45f, 0.18f, 1f);
            shipRenderer.color = Color.Lerp(baseShipColor, heatColor, Mathf.Clamp01(pulse));
        }

        if (overheatParticles == null)
        {
            return;
        }

        ParticleSystem.EmissionModule emission = overheatParticles.emission;
        if (overheated)
        {
            float overheatAmount = Mathf.InverseLerp(overheatThreshold, 1f, weaponHeat);
            emission.rateOverTime = Mathf.Lerp(12f, 34f, overheatAmount);
            if (!overheatParticles.isPlaying)
            {
                overheatParticles.Play();
            }
        }
        else
        {
            emission.rateOverTime = 0f;
            if (overheatParticles.isPlaying)
            {
                overheatParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }

    private void PublishHeatUI()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.UpdateHeatUI(weaponHeat, IsOverheated());
        }
    }

    private void FitShieldToShipSprite()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return;
        }

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
        shieldRadiusX = Mathf.Max(shieldRadiusX, spriteSize.x * 0.68f);
        shieldRadiusY = Mathf.Max(shieldRadiusY, spriteSize.y * 0.68f);
    }

    private void ResetShieldVisual()
    {
        if (shieldVisual != null)
        {
            shieldVisual.startWidth = 0.09f;
            shieldVisual.endWidth = 0.09f;
            SetShieldColor(0.9f);
        }

        if (shieldVisualTransform != null)
        {
            shieldVisualTransform.localPosition = new Vector3(0f, shieldYOffset, 0f);
            shieldVisualTransform.localScale = Vector3.one;
            shieldVisualTransform.localRotation = Quaternion.identity;
        }
    }

    private void CreateOverheatParticles()
    {
        GameObject effectObject = new GameObject("Overheat Sparks");
        effectObject.transform.SetParent(transform, false);
        effectObject.transform.localPosition = new Vector3(0f, 0.35f, 0f);

        overheatParticles = effectObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = overheatParticles.main;
        main.duration = 0.35f;
        main.startLifetime = 0.22f;
        main.startSpeed = 0.55f;
        main.startSize = 0.08f;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.55f, 0.12f, 0.95f),
            new Color(1f, 0.12f, 0.02f, 0.7f));
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = overheatParticles.emission;
        emission.rateOverTime = 0f;

        ParticleSystem.ShapeModule shape = overheatParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.35f;

        ParticleSystemRenderer particleRenderer = overheatParticles.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sortingOrder = 24;

        overheatParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void SetShieldColor(float alpha)
    {
        if (shieldVisual == null)
        {
            return;
        }

        Color cyan = new Color(0.18f, 0.95f, 1f, alpha);
        Color whiteCyan = new Color(0.92f, 1f, 1f, alpha);
        shieldVisual.startColor = cyan;
        shieldVisual.endColor = whiteCyan;
    }

    private void SetShieldVisual(bool isVisible)
    {
        if (shieldVisual != null)
        {
            shieldVisual.enabled = isVisible;
        }
    }
}
