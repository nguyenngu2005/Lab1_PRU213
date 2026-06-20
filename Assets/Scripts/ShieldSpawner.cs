using UnityEngine;

/// <summary>
/// Spawns shield power-ups rarely so they feel valuable.
/// </summary>
public class ShieldSpawner : MonoBehaviour
{
    public float firstSpawnDelay = 6f;
    public bool guaranteeFirstSpawn = true;
    public float spawnInterval = 12f;

    [Range(0f, 1f)]
    public float spawnChance = 0.2f;

    public float screenXLimit = 7.5f;
    public float spawnY = 6.4f;

    private bool firstSpawnRolled;
    private float nextSpawnTime;

    private void Start()
    {
        nextSpawnTime = Time.time + firstSpawnDelay;
    }

    private void Update()
    {
        if (Time.time < nextSpawnTime)
        {
            return;
        }

        nextSpawnTime = Time.time + spawnInterval;
        TrySpawnShield();
    }

    private void TrySpawnShield()
    {
        if (FindAnyObjectByType<ShieldPowerUp>() != null)
        {
            return;
        }

        bool shouldSpawn = !firstSpawnRolled && guaranteeFirstSpawn;
        firstSpawnRolled = true;

        if (!shouldSpawn && Random.value > spawnChance)
        {
            return;
        }

        GameObject shieldObject = new GameObject("Shield PowerUp");
        shieldObject.transform.position = new Vector3(Random.Range(-screenXLimit, screenXLimit), spawnY, 0f);
        shieldObject.AddComponent<ShieldPowerUp>();
    }
}
