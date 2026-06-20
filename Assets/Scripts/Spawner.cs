using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns asteroid prefabs across random horizontal slots.
/// </summary>
public class Spawner : MonoBehaviour
{
    public GameObject[] asteroidPrefabs;
    public float spawnRate = 2f;

    [Header("Spawning Positions")]
    public float screenXLimit = 8f;
    public int totalSlots = 5;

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
            SpawnObject();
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

    private void SpawnObject()
    {
        if (asteroidPrefabs == null || asteroidPrefabs.Length == 0)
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

        int randomPrefabIndex = Random.Range(0, asteroidPrefabs.Length);
        Instantiate(asteroidPrefabs[randomPrefabIndex], spawnPosition, Quaternion.identity);
    }
}
