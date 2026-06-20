using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns collectible stars independently from asteroid spawning.
/// </summary>
public class StarSpawner : MonoBehaviour
{
    [Header("Star Settings")]
    public GameObject starPrefab;
    public float spawnRate = 4f;

    [Header("Spawning Positions")]
    public float screenXLimit = 8f;
    public int totalSlots = 4;

    private readonly List<int> availableSlots = new List<int>();
    private float nextSpawn;

    private void Start()
    {
        ResetSlots();
    }

    private void Update()
    {
        if (Time.time > nextSpawn)
        {
            nextSpawn = Time.time + spawnRate;
            SpawnStar();
        }
    }

    private void ResetSlots()
    {
        availableSlots.Clear();

        for (int i = 0; i < totalSlots; i++)
        {
            availableSlots.Add(i);
        }
    }

    private void SpawnStar()
    {
        if (starPrefab == null)
        {
            return;
        }

        if (availableSlots.Count == 0)
        {
            ResetSlots();
        }

        int randomListIndex = Random.Range(0, availableSlots.Count);
        int chosenSlot = availableSlots[randomListIndex];
        availableSlots.RemoveAt(randomListIndex);

        float slotWidth = (screenXLimit * 2f) / totalSlots;
        float minX = -screenXLimit + chosenSlot * slotWidth;
        float maxX = minX + slotWidth;
        float finalX = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(finalX, 10f, 0f);

        Instantiate(starPrefab, spawnPosition, Quaternion.identity);
    }
}
