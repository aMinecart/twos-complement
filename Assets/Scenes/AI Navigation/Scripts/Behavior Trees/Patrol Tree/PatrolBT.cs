using BehaviorTree;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PlaceOnNavMesh))]
public class PatrolBT : TreeSetup
{
    private GameObject player;
    private float runDistance = 10f;

    public float visionRange;
    public float attackRange;
    public float visionAngle = 45f;
    public float heatRate = 0.25f;

    public float speed = 2f;

    protected override Node SetupTree()
    {
        player = PlayerReference.Instance.gameObject;
        Node root = new Selector(new List<Node>
        {
            new Sequence(new List<Node>
            {
                new CheckRangedTooClose(player, gameObject, runDistance),
                new AddHeat(heatRate),
                new TaskRunAway(player, gameObject, runDistance),
            }),

            new Sequence(new List<Node>
            {
                new CheckCanShoot(player, gameObject, attackRange),
                 new AddHeat(heatRate),
                new TaskAttack(gameObject, player),
            }),

            new Sequence(new List<Node>
            {
                new CheckCanSee(player, gameObject, visionRange, visionAngle),
                 new AddHeat(heatRate),
                new TaskWalkTowards(gameObject, player, speed),
            }),

            new PatrolTask(gameObject),
        });

        return root;
    }
}
