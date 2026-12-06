using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(HealthTracker))]
public class EnemyDeath : MonoBehaviour
{
    [Header("For Bosses")]
    public GameObject BossArenaWalls;
    public GameObject BossArenaColliders;
    public GameObject teleporter;
    private HealthTracker health;
    private EnemyAnimationController animationController;

    [Header("Other")]
    [SerializeField] private BuffPickup buffPickupPrefab;
    [SerializeField] private EquipmentPickup equipmentPickupPrefab;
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
        if (buffPickupPrefab != null)
        {
            // Spawn random buff at enemy location
            BuffPickup.CreateRandBuffPickup(
                GameManager.rng,
                buffPickupPrefab,
                transform.position
            );
        }
        else
        {
            Debug.LogError($"Enemy {name} lacks a buff base object. Please assign its prefab a base for buffPickupPrefab");
        }

        // Spawn random equipment at enemy location (if available)
        if (equipmentPickupPrefab != null)
        {
            EquipmentPickup.CreateRandEquipmentPickup(
                GameManager.rng,
                equipmentPickupPrefab,
                transform.position
            );
        }

        if (gameObject.tag == "Boss")
        {
            if(BossArenaWalls != null) BossArenaWalls.SetActive(false);
            if(BossArenaColliders != null) BossArenaColliders.SetActive(false);
            if(teleporter != null) teleporter.GetComponent<TeleporterCode>().enabled = true;
            //TODO: Spawn Weapon Here
            Destroy(gameObject);
            return;
        }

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