using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(-50)]
public class EnemyConfigurator : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;

    [Header("Auto-found if left empty")]
    [SerializeField] private HealthTracker health;
    [SerializeField] private Weapon weapon;
    [SerializeField] private EnemyAttackerTester attacker;
    [SerializeField] private NavMeshAgent agent;   // optional

    public EnemyStats Stats => stats;

    private void Awake()
    {
        if (stats == null)
        {
            Debug.LogWarning("EnemyConfigurator: no stats assigned on " + name, this);
            return;
        }

        if (health == null) health = GetComponent<HealthTracker>();
        if (weapon == null) weapon = GetComponentInChildren<Weapon>();
        if (attacker == null) attacker = GetComponent<EnemyAttackerTester>();
        if (agent == null) agent = GetComponent<NavMeshAgent>();

        if (health != null)
            health.InitializeHealth(stats.maxHealth, stats.maxHealth, health.DamageResist);

        if (weapon != null)
            weapon.ApplyStats(stats.damage, stats.fireInterval, stats.attackRange);

        if (attacker != null)
            attacker.Configure(stats.attackRange, stats.reactionTime);

        if (agent != null)
            agent.speed = stats.moveSpeed;
    }
}