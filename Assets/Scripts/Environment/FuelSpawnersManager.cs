using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FuelSpawnersManager : MonoBehaviour {
    public Fire fire;
    public int fuelSpawnCount = 10;
    public int staggerSpawnPerCount = 10;
    public float prioritizeWithinDistance = 20f;
    public int prioritizeWithinDistanceCount = 5;
    [Header("State")]
    public List<Fuel> spawnedFuel;
    public List<FuelSpawner> fuelSpawners;

    void Start() {
        SetAllFuelSpawners();
        StartCoroutine(SpawnFuel());
    }

    public void SetAllFuelSpawners() {
        spawnedFuel = FindObjectsByType<Fuel>(FindObjectsSortMode.None).ToList();
        fuelSpawners = FindObjectsByType<FuelSpawner>(FindObjectsSortMode.None).ToList();

        Fire fire = FindFirstObjectByType<Fire>();

        foreach(FuelSpawner fuelSpawner in fuelSpawners) {
            fuelSpawner.distanceToFire = Vector3.Distance(fuelSpawner.transform.position, fire.transform.position);
        }
    }

    public void AddFuel(Fuel fuel) {
        spawnedFuel.Add(fuel);
    }

    private List<FuelSpawner> GetRandomizedSpawners(List<FuelSpawner> fuelSpawners, int count = 10) {
        System.Random rng = new();

        return fuelSpawners.OrderBy(x => rng.Next()).Take(count).ToList();
    }

    private IEnumerator SpawnFuel() {
        List<FuelSpawner> availableSpawners = fuelSpawners;
        List<FuelSpawner> randomizedPrioritizedSpawners = GetRandomizedSpawners(fuelSpawners.Where(spawner => spawner.distanceToFire < prioritizeWithinDistance).ToList(), prioritizeWithinDistanceCount);
        List<FuelSpawner> randomizedRemainingSpawners = GetRandomizedSpawners(fuelSpawners.Where(i => randomizedPrioritizedSpawners.Where(j => i == j).ToList().Count == 0).ToList(), fuelSpawnCount - prioritizeWithinDistanceCount);
        List<FuelSpawner> randomizedSpawners = randomizedPrioritizedSpawners.Concat(randomizedRemainingSpawners).ToList();

        if (randomizedSpawners.Count == 0) yield return null;

        for (int i = 0; i < Mathf.Min(fuelSpawnCount, fuelSpawners.Count); i++) {
            randomizedSpawners[i].Spawn();

            if (i % staggerSpawnPerCount == 0) yield return new WaitForEndOfFrame();
        }
    }
}
