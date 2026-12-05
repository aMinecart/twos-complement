using UnityEngine;

// Spawns a weapon pickup when a boss dies
[RequireComponent(typeof(HealthTracker))]
public class BossWeaponReward : MonoBehaviour
{
    [Header("Boss Reward")]
    [SerializeField] private GameObject rewardPickupPrefab;
    [SerializeField] private float spawnHeight = 0.5f;

    private HealthTracker health;
    private bool rewardSpawned;

    private void Awake()
    {
        health = GetComponent<HealthTracker>();
    }

    private void OnEnable()
    {
        health.OnDeath += SpawnReward;
    }

    private void OnDisable()
    {
        health.OnDeath -= SpawnReward;
    }

    private void SpawnReward()
    {
        if (rewardSpawned || rewardPickupPrefab == null)
            return;

        rewardSpawned = true;

        Vector3 spawnPosition =
            transform.position + Vector3.up * spawnHeight;

        // Spawn separately from the boss so pickup survives its death
        Instantiate(
            rewardPickupPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log(gameObject.name + ": Weapon reward dropped.");
    }
}