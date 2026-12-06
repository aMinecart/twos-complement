using UnityEngine;
using UnityEngine.AI;
using BehaviorTree;

// Handles aggressive melee combat
public class BossEnragedTask : Node
{
    private readonly MilitaryBossController boss;
    private readonly NavMeshAgent agent;
    private readonly MeleeWeapon claws;

    private readonly BossClawCombo clawCombo;
    private readonly BossCharge charge;
    private readonly BossGroundSlam groundSlam;
    
    private readonly float slamActivationDistance;
    private readonly float aimHeight;
    private readonly float minimumChargeDistance;
    private readonly float maximumChargeDistance;

    private readonly float rotationSpeed = 720f;

    public BossEnragedTask(
        MilitaryBossController boss,
        float aimHeight,
        float slashInterval,
        float comboCooldown,
        float chargeDamage,
        float chargeSpeed,
        float chargeWindUp,
        float chargeRecovery,
        float chargeCooldown,
        float chargeHitRadius,
        float minimumChargeDistance,
        float maximumChargeDistance,
        float slamDamage,
        float slamRadius,
        float slamActivationDistance,
        float slamWindUp,
        float slamRecovery,
        float slamCooldown)
    {
        this.boss = boss;
        this.aimHeight = aimHeight;

        this.minimumChargeDistance =
            minimumChargeDistance;

        this.maximumChargeDistance =
            maximumChargeDistance;

        this.slamActivationDistance = 
            slamActivationDistance;

        agent = boss.Agent;
        claws = boss.Claws;

        clawCombo = new BossClawCombo(
            boss,
            slashInterval,
            comboCooldown
        );

        charge = new BossCharge(
            boss,
            chargeDamage,
            chargeSpeed,
            chargeWindUp,
            chargeRecovery,
            chargeCooldown,
            chargeHitRadius
        );

        groundSlam = new BossGroundSlam(
            boss,
            slamDamage,
            slamRadius,
            slamWindUp,
            slamRecovery,
            slamCooldown
           );
    }

    public override NodeState Evaluate()
    {
        if (!boss.CanAct ||
            boss.CurrentPhase != MilitaryBossPhase.Enraged)
        {
            return NodeState.FAILURE;
        }

        if (PlayerReference.Instance == null)
        {
            clawCombo.Cancel();
            charge.Cancel();
            groundSlam.Cancel();

            boss.StopMovement();
            return NodeState.FAILURE;
        }

        Transform player =
            PlayerReference.Instance.transform;

        clawCombo.UpdateCooldown();
        charge.UpdateCooldown();
        groundSlam.UpdateCooldown();

        // Finish active attacks before new actions
        if (groundSlam.IsActive)
        {
            groundSlam.Tick(player);
            return NodeState.RUNNING;
        }

        if (charge.IsActive)
        {
            charge.Tick(player);
            return NodeState.RUNNING;
        }

        if (clawCombo.IsAttacking)
        {
            AimAtPlayer(player);
            clawCombo.Tick();

            return NodeState.RUNNING;
        }

        float distance = Vector3.Distance(
            boss.transform.position,
            player.position
        );

        // Use ground slam against player when available
        if (distance <= slamActivationDistance &&
            groundSlam.CanSlam)
        {
            if (groundSlam.StartSlam())
            {
                return NodeState.RUNNING;
            }
        }

        // Use claw combo when player is close
        if (distance <= claws.Range)
        {
            boss.StopMovement();
            AimAtPlayer(player);

            if (clawCombo.StartCombo())
            {
                clawCombo.Tick();
            }

            return NodeState.RUNNING;
        }

        // Charge only when player is within certain distance and attack is available
        if (distance >= minimumChargeDistance &&
            distance <= maximumChargeDistance &&
            charge.CanCharge)
        {
            if (charge.StartCharge(player))
            {
                return NodeState.RUNNING;
            }
        }

        // Pursue player when none of the attacks are available
        ChasePlayer(player);

        return NodeState.RUNNING;
    }

    private void AimAtPlayer(Transform player)
    {
        if (agent != null)
        {
            agent.updateRotation = false;
        }

        Vector3 direction =
            player.position - boss.transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            boss.transform.rotation =
                Quaternion.RotateTowards(
                    boss.transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
        }

        // Aim melee weapon toward player's body
        if (claws.FiringOrigin != null)
        {
            Vector3 aimPosition =
                player.position + Vector3.up * aimHeight;

            claws.FiringOrigin.LookAt(aimPosition);
        }
    }

    private void ChasePlayer(Transform player)
    {
        if (agent == null ||
            !agent.isActiveAndEnabled ||
            !agent.isOnNavMesh)
        {
            return;
        }

        // Project player's position onto NavMesh
        if (!NavMesh.SamplePosition(
            player.position,
            out NavMeshHit hit,
            2f,
            agent.areaMask))
        {
            boss.StopMovement();
            return;
        }

        agent.speed = boss.EnragedSpeed;
        agent.updateRotation = true;
        agent.isStopped = false;

        if (!agent.SetDestination(hit.position))
        {
            boss.StopMovement();
        }
    }
}