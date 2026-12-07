using UnityEngine;
using UnityEngine.AI;
using BehaviorTree;
using System.Runtime.InteropServices.WindowsRuntime;

// Handles ranged combat and movement: Commander phase
public class BossCommanderTask : Node
{
    private readonly MilitaryBossController boss;
    private readonly HeavyPlasmaRifle rifle;
    private readonly NavMeshAgent agent;

    private readonly float minimumDistance;
    private readonly float preferredDistance;
    private readonly float aimHeight;

    // Alternate between burst and suppression whenever possible
    private bool preferSuppression = false;

    // Defensive movement settings 
    private readonly float retreatBuffer = 2f;
    private readonly float strafeDistance = 5f;
    private readonly float rotationSpeed = 540f;
    private bool strafeRight = true;

    public BossCommanderTask(
        MilitaryBossController boss,
        float minimumDistance,
        float preferredDistance,
        float aimHeight)
    {
        this.boss = boss;
        this.minimumDistance = minimumDistance;
        this.preferredDistance = Mathf.Max(
            minimumDistance + 1f,
            preferredDistance
        );
        this.aimHeight = aimHeight;

        rifle = boss.PlasmaRifle;
        agent = boss.Agent;
    }
    public override NodeState Evaluate()
    {
        if (!boss.CanAct ||
            boss.CurrentPhase != MilitaryBossPhase.Commander)
        {
            return NodeState.FAILURE;
        }

        if (PlayerReference.Instance == null)
        {
            boss.StopMovement();
            return NodeState.FAILURE;
        }

        Transform player = PlayerReference.Instance.transform;

        if (!rifle.isActiveAndEnabled)
        {
            return NodeState.FAILURE;
        }

        float distance = Vector3.Distance(
            boss.transform.position,
            player.position
        );

        // Movement & combat seperately evaluated so when retreating the boss can still attack 
        if (distance < minimumDistance)
        {
            DefensiveMovement(player);
        }
        else if (distance > rifle.Range && !rifle.IsBursting)
        {
            MoveTowardsPlayer(player);
            return NodeState.RUNNING;
        }
        else if (distance > preferredDistance)
        {
            ApproachPlayer(player);
        }
        else
        {
            // Keep moving sideways while within combat distance
            if (!StrafeAroundPlayer(player))
            {
                boss.StopMovement();
            }
        }

        AimAtPlayer(player);

        // Finish burst before starting any other action
        if (rifle.IsBursting)
        {
            return NodeState.RUNNING;
        }


        if (rifle.CurrentAmmo <= 0)
        {
            rifle.Reload();
            return NodeState.RUNNING;
        }

        // Use suppression after a burst when cooldown and ammunition requirements are met
        if (preferSuppression && rifle.CanSuppress)
        {
            rifle.SuppressionFire();
            preferSuppression = false;

            return NodeState.RUNNING;
        }

        // Use normal bursts while suppression is unavailable
        if (rifle.Attack())
        {
            preferSuppression = true;
        }

        return NodeState.RUNNING;
    }

    private void AimAtPlayer(Transform player)
    {
        // Body rotation and navigation seperate
        // Boss continues to face player while retreating 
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

        // Adjust the firing origin to account for player height
        if (rifle.FiringOrigin != null)
        {
            Vector3 aimPosition =
                player.position + Vector3.up * aimHeight;

            rifle.FiringOrigin.LookAt(aimPosition);
        }
    }

    private void DefensiveMovement(Transform player)
    {
        // Backpedal
        if (RetreatFromPlayer(player))
        {
            return;
        }

        // Try moving sideways if blocked
        if (StrafeAroundPlayer(player))
        {
            return;
        }

        // Stay in current position & continue attacking if trapped
        boss.StopMovement();
    }

    private void MoveTowardsPlayer(Transform player)
    {
        // Restore automatic rotation when chasing
        if (agent != null)
        {
            agent.updateRotation = true;
        }

        if (!MoveTo(player.position))
        {
            boss.StopMovement();
        }
    }

    private void ApproachPlayer(Transform player)
    {
        Vector3 direction =
            player.position - boss.transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            boss.StopMovement();
            return;
        }

        // Approach the player without getting too close
        Vector3 destination =
            player.position -
            direction.normalized * (preferredDistance - 2f);

        destination.y = boss.transform.position.y;

        if (!MoveTo(destination))
        {
            // Try moving sideways if the direct path is blocked
            if (!StrafeAroundPlayer(player))
            {
                boss.StopMovement();
            }
        }
    }

    private bool RetreatFromPlayer(Transform player)
    {
        Vector3 direction =
            boss.transform.position - player.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = -boss.transform.forward;
        }

        Vector3 retreatPosition =
            player.position +
            direction.normalized * (minimumDistance + retreatBuffer);

        return MoveTo(retreatPosition);
    }

    private bool StrafeAroundPlayer(Transform player)
    {
        Vector3 direction =
            player.position - boss.transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = boss.transform.forward;
        }

        // Calculate perpendicular direction
        Vector3 right = Vector3.Cross(
            Vector3.up,
            direction.normalized
        );

        Vector3 sideDirection =
            strafeRight ? right : -right;

        Vector3 strafePosition =
            boss.transform.position +
            sideDirection * strafeDistance;

        if (MoveTo(strafePosition))
        {
            return true;
        }

        // Try opposite side
        strafeRight = !strafeRight;

        strafePosition =
            boss.transform.position -
            sideDirection * strafeDistance;

        return MoveTo(strafePosition);
    }

    private bool MoveTo(Vector3 destination)
    {
        if (agent == null ||
            !agent.isActiveAndEnabled ||
            !agent.isOnNavMesh)
        {
            return false;
        }

        // Find valid navigation position near the destination
        if (!NavMesh.SamplePosition(
            destination,
            out NavMeshHit hit,
            2f,
            agent.areaMask))
        {
            boss.StopMovement();
            return false;
        }

        // Reject destinations without meaningful movement
        Vector3 displacement =
            hit.position - boss.transform.position;

        displacement.y = 0f;

        if (displacement.sqrMagnitude < 0.25f)
        {
            return false;
        }

        // Reject unreachable destinations 
        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path) ||
            path.status != NavMeshPathStatus.PathComplete)
        {
            boss.StopMovement();
            return false;
        }

        agent.speed = boss.CommanderSpeed;
        agent.isStopped = false;

        return agent.SetPath(path);
    }
}