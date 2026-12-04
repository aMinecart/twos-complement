using UnityEngine;

[RequireComponent(typeof(HealthTracker))]
public class EnemyDeath : MonoBehaviour
{
    private HealthTracker health;
    private EnemyAnimationController animationController;

    [SerializeField] private BuffPickup basePickupPrefab;
    [SerializeField] private float deathAnimationDuration = 5.6f;

    void Awake()
    {
        // Get health and animation components
        health = GetComponent<HealthTracker>();
        animationController = GetComponent<EnemyAnimationController>();
    }

    void OnEnable()
    {
        // Listen for death event
        Debug.Log("GameObject name: " + gameObject.name);
        health.OnDeath += HandleDeath;
    }

    void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        // Spawn random buff at enemy location
        BuffPickup.CreateRandBuffPickup(
            GameManager.rng,
            basePickupPrefab,
            transform.position
        );

        // Increase global heat value
        if (HeatController.Instance != null)
        {
            HeatController.Instance.currentHeat += 5;
        }

        // Enemies without animations keep their original death behavior
        if (animationController == null)
        {
            Destroy(gameObject);
            return;
        }

        // Stop enemy behavior trees
        foreach (var tree in GetComponentsInChildren<BehaviorTree.TreeSetup>())
        {
            tree.enabled = false;
        }

        // Disable weapons so the enemy cannot attack after death
        foreach (Weapon weapon in GetComponentsInChildren<Weapon>())
        {
            weapon.enabled = false;
        }

        // Disable colliders so the dead enemy does not block the player
        foreach (Collider enemyCollider in GetComponentsInChildren<Collider>())
        {
            enemyCollider.enabled = false;
        }

        // Play death animation before removing the enemy
        animationController.PlayDeath();
        Destroy(gameObject, deathAnimationDuration);
    }
}