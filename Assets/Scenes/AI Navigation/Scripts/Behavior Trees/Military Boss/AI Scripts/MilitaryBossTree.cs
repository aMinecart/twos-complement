using System.Collections.Generic;
using UnityEngine;
using BehaviorTree;

// Main behavior tree for military boss
[RequireComponent(typeof(MilitaryBossController))]
public class MilitaryBossTree : TreeSetup
{
    [Header("Commander Settings")]
    [SerializeField] private float minimumCombatDistance = 8f;
    [SerializeField] private float preferredCombatDistance = 15f;
    [SerializeField] private float playerAimHeight = 1f;

    [Header("Enraged -> Claw Settings")]
    [SerializeField] private float slashInterval = 0.4f;
    [SerializeField] private float comboCooldown = 2f;

    [Header("Enraged -> Charge Settings")]
    [SerializeField] private float chargeDamage = 35f;
    [SerializeField] private float chargeSpeed = 10f;

    [Header("Enraged - Ground Slam Settings")]
    [SerializeField] private float slamDamage = 30f;
    [SerializeField] private float slamRadius = 5f;
    [SerializeField] private float slamActivationDistance = 4f;

    // Slam preparation, recovery, and cooldown durations
    [SerializeField] private float slamWindUp = 1.2f;
    [SerializeField] private float slamRecovery = 1.5f;
    [SerializeField] private float slamCooldown = 10f;

    // Charge preparation, recovery and cooldown durations
    [SerializeField] private float chargeWindUp = 0.8f;
    [SerializeField] private float chargeRecovery = 1f;
    [SerializeField] private float chargeCooldown = 7f;

    // Distance requirements for charge activation and contact damage
    [SerializeField] private float chargeHitRadius = 1.5f;
    [SerializeField] private float minimumChargeDistance = 6f;
    [SerializeField] private float maximumChargeDistance = 15f;
    private MilitaryBossController boss;

    protected override Node SetupTree()
    {
        boss = GetComponent<MilitaryBossController>();

        // Each phase has its own branch -> only active phase can control movement and attacks
        Node root = new Selector(new List<Node>
        {
            // Comander Phase
            new Sequence(new List<Node>
            {
                new CheckBossPhase(
                    boss,
                    MilitaryBossPhase.Commander
                ),

                new BossCommanderTask(
                    boss,
                    minimumCombatDistance,
                    preferredCombatDistance,
                    playerAimHeight
                )
            }),

            // Overdrive Phase
            new Sequence(new List<Node>
            {
                new CheckBossPhase(
                    boss,
                    MilitaryBossPhase.Overdrive
                ),

                new BossOverdriveTask(
                    boss,
                    playerAimHeight
                )
            }),

            // Enraged Phase
            new Sequence(new List<Node>
            {
                new CheckBossPhase(
                    boss,
                    MilitaryBossPhase.Enraged
                ),

                new BossEnragedTask(
                    boss,
                    playerAimHeight,
                    slashInterval,
                    comboCooldown,
                    chargeDamage,
                    chargeSpeed,
                    chargeWindUp,
                    chargeRecovery,
                    chargeCooldown,
                    chargeHitRadius,
                    minimumChargeDistance,
                    maximumChargeDistance,
                    slamDamage,
                    slamRadius,
                    slamActivationDistance,
                    slamWindUp,
                    slamRecovery,
                    slamCooldown
                )
            })
        });

        return root;
    }
}