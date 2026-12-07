using BehaviorTree;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PlaceOnNavMesh))]
public class MeleeTree : TreeSetup
{
    private GameObject player;
    private EnemyAnimationController animationController;

    public UnityEngine.Transform[] spawn;
    public float visionRange;
    public float attackRange;
    public float visionAngle = 45f;
    public float speed = 2f;
    public float heatRate = 0.25f;

    protected override Node SetupTree()
    {
        player = PlayerReference.Instance.gameObject;

        animationController = GetComponent<EnemyAnimationController>();

        Node root = new Selector(new List<Node>
        {
            new Sequence(new List<Node>
            {
                new CheckInMeleeRange(player, gameObject, attackRange),
                new AddHeat(heatRate),
                new TaskAttack(gameObject, player),
            }),

            new Sequence(new List<Node>
            {
                new CheckCanSee(player, gameObject, visionRange, visionAngle),
                 new AddHeat(heatRate),
                new TaskWalkTowards(gameObject, player, speed),
            }),

            new TaskReturnToSpawn(spawn, gameObject),
        });

        return root;
    }

    private void LateUpdate()
    {
        // Only update combat animations on animated enemies
        if (animationController == null || player == null)
            return;

        float distance = Vector3.Distance(
            player.transform.position,
            transform.position
        );

        bool inCombat = distance < attackRange;

        animationController.SetCombatState(inCombat);
    }
}