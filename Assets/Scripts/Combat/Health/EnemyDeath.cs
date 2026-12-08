using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(HealthTracker))]
public class EnemyDeath : MonoBehaviour
{
    private static readonly float explodeOnDeathRadiusModifier = 1.5f;

    [Header("For Bosses")]
    public GameObject BossArenaWalls;
    public GameObject BossArenaColliders;
    public GameObject teleporter;
    public GameObject drop;
    private HealthTracker health;
    private EnemyAnimationController animationController;

    [Header("Other")]
    [SerializeField] private BuffPickup buffPickupPrefab;
    [SerializeField] private EquipmentPickup equipmentPickupPrefab;
    [SerializeField] private float deathAnimationDuration = 5.6f;
    private float proportionDamageOnExplode = 0.4f;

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
        if (buffPickupPrefab != null)
        {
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
        if (equipmentPickupPrefab != null && GameManager.rng.Next(3) == 1)
        {
            EquipmentPickup.CreateRandEquipmentPickup(
                GameManager.rng,
                equipmentPickupPrefab,
                transform.position
            );
        }

        // Create explosion on death if requested 
        if (GameManager.explodeOnDeath)
        {
            Collider[] hitEnemies = Physics.OverlapSphere(transform.position, transform.lossyScale.magnitude * explodeOnDeathRadiusModifier);

            foreach (Collider collider in hitEnemies)
            {
                if (!(collider.CompareTag("Enemy") || collider.CompareTag("Boss")))
                {
                    continue;
                }

                HealthTracker enemyHealth = collider.gameObject.GetComponentInChildren<HealthTracker>();
                if (enemyHealth != null)
                {
                    // deal percentage of this enemy's max health as damage to any hit enemies
                    enemyHealth.TakeDamage(this.health.MaxHealth * proportionDamageOnExplode);
                }
            }
        }
        
        if (gameObject.CompareTag("Boss"))
        {
            if(BossArenaWalls != null) BossArenaWalls.SetActive(false);
            if(BossArenaColliders != null) BossArenaColliders.SetActive(false);
            if(teleporter != null) teleporter.GetComponent<TeleporterCode>().enabled = true;
            if(drop != null) Instantiate(drop, gameObject.transform.position, Quaternion.identity);
            //TODO: Spawn Weapon Here
            Destroy(gameObject);
            return;
        }

        // Signal to the player that an enemy has died
        if (PlayerReference.Instance != null)
        {
            PlayerReference.InvokeEnemyDied();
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 1, 1, 0.5f);
        Gizmos.DrawSphere(transform.position, transform.lossyScale.magnitude * explodeOnDeathRadiusModifier);
    }
}