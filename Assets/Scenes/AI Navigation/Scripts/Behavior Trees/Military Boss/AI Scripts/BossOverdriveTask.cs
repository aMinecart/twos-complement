using UnityEngine;
using UnityEngine.AI;
using BehaviorTree;

// Handles cannon targeting and sustained fire during Overdrive
public class BossOverdriveTask : Node
{
    private readonly MilitaryBossController boss;
    private readonly HeavyPulseCannon cannon;
    private readonly NavMeshAgent agent;

    private readonly float aimHeight;
    private readonly float rotationSpeed = 360f;

    public BossOverdriveTask(
        MilitaryBossController boss,
        float aimHeight)
    {
        this.boss = boss;
        this.aimHeight = aimHeight;

        cannon = boss.PulseCannon;
        agent = boss.Agent;
    }

    public override NodeState Evaluate()
    {
        if (!boss.CanAct ||
            boss.CurrentPhase != MilitaryBossPhase.Overdrive)
        {
            return NodeState.FAILURE;
        }

        if (PlayerReference.Instance == null)
        {
            boss.StopMovement();
            return NodeState.FAILURE;
        }

        if (!cannon.isActiveAndEnabled)
        {
            return NodeState.FAILURE;
        }

        Transform player = PlayerReference.Instance.transform;

        // Vulnerable during overheat recovery period
        if (boss.IsRecovering || cannon.IsOverheated)
        {
            boss.StopMovement();
            return NodeState.RUNNING;
        }

        // Track player while preping cannon
        if (boss.IsSpinningUp)
        {
            boss.StopMovement();
            AimAtPlayer(player);

            return NodeState.RUNNING;
        }

        float distance = Vector3.Distance(
            boss.transform.position,
            player.position
        );

        // Approach the player if outside range
        if (distance > cannon.Range)
        {
            MoveTowardsPlayer(player);
            AimAtPlayer(player);

            return NodeState.RUNNING;
        }

        boss.StopMovement();
        AimAtPlayer(player);

        if (cannon.CurrentAmmo <= 0)
        {
            cannon.Reload();
            return NodeState.RUNNING;
        }

        // Weapon handles its firing interval, ammunition consumption, and heat
        cannon.Attack();

        return NodeState.RUNNING;
    }

    private void AimAtPlayer(Transform player)
    {
        // Control rotation seperate from navigation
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

        if (cannon.FiringOrigin != null)
        {
            Vector3 aimPosition =
                player.position + Vector3.up * aimHeight;

            cannon.FiringOrigin.LookAt(aimPosition);
        }
    }

    private void MoveTowardsPlayer(Transform player)
    {
        if (agent == null ||
            !agent.isActiveAndEnabled ||
            !agent.isOnNavMesh)
        {
            return;
        }

        if (!NavMesh.SamplePosition(
            player.position,
            out NavMeshHit hit,
            2f,
            agent.areaMask))
        {
            boss.StopMovement();
            return;
        }

        agent.speed = boss.OverdriveSpeed;
        agent.isStopped = false;

        if (!agent.SetDestination(hit.position))
        {
            boss.StopMovement();
        }
    }
}