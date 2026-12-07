using UnityEngine;
using UnityEngine.AI;

// Handles charge, contact damage anmd recovery
public class BossCharge
{
    private enum ChargeState
    {
        Idle,
        WindUp,
        Charging,
        Recovery
    }

    private readonly MilitaryBossController boss;
    private readonly NavMeshAgent agent;

    private readonly float chargeDamage;
    private readonly float chargeSpeed;
    private readonly float windUpTime;
    private readonly float recoveryTime;
    private readonly float chargeCooldown;
    private readonly float hitRadius;

    private ChargeState currentState = ChargeState.Idle;

    private Vector3 chargeTarget;
    private Vector3 previousPosition;

    private float stateTimer;
    private float cooldownTimer;

    private bool hasHitPlayer;

    private float originalStoppingDistance;

    public bool IsActive =>
        currentState != ChargeState.Idle;

    public bool CanCharge =>
        !IsActive && cooldownTimer <= 0f;

    public BossCharge(
        MilitaryBossController boss,
        float chargeDamage,
        float chargeSpeed,
        float windUpTime,
        float recoveryTime,
        float chargeCooldown,
        float hitRadius)
    {
        this.boss = boss;
        this.chargeDamage = chargeDamage;
        this.chargeSpeed = chargeSpeed;
        this.windUpTime = windUpTime;
        this.recoveryTime = recoveryTime;
        this.chargeCooldown = chargeCooldown;
        this.hitRadius = hitRadius;

        agent = boss.Agent;
    }

    public void UpdateCooldown()
    {
        cooldownTimer = Mathf.Max(
            0f,
            cooldownTimer - Time.deltaTime
        );
    }

    public bool StartCharge(Transform player)
    {
        if (!CanCharge || !boss.CanAct ||
            !CanNavigate() || player == null)
        {
            return false;
        }

        // Find valid destination near player's pos
        if (!NavMesh.SamplePosition(
            player.position,
            out NavMeshHit hit,
            2f,
            agent.areaMask))
        {
            return false;
        }

        // Requires clear direct navigation route
        // Charge doesn't turn corners to follow player
        if (agent.Raycast(hit.position, out _))
        {
            return false;
        }

        chargeTarget = hit.position;
        hasHitPlayer = false;
        originalStoppingDistance = agent.stoppingDistance;

        currentState = ChargeState.WindUp;
        stateTimer = windUpTime;

        boss.StopMovement();
        FaceChargeTarget();

        Debug.Log("Military Boss: Preparing charge.");

        // TODO: Charge animation/effects

        return true;
    }

    public void Tick(Transform player)
    {
        if (!IsActive)
        {
            return;
        }

        if (!boss.CanAct ||
            !CanNavigate() || player == null)
        {
            Cancel();
            return;
        }

        switch (currentState)
        {
            case ChargeState.WindUp:
                UpdateWindUp();
                break;

            case ChargeState.Charging:
                UpdateCharge(player);
                break;

            case ChargeState.Recovery:
                UpdateRecovery();
                break;
        }
    }

    private void UpdateWindUp()
    {
        boss.StopMovement();
        FaceChargeTarget();

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            BeginCharge();
        }
    }

    private void BeginCharge()
    {
        currentState = ChargeState.Charging;

        previousPosition = boss.transform.position;

        agent.speed = chargeSpeed;

        // Allow the boss to get close enough to hit the player
        agent.stoppingDistance = 0.2f;

        agent.isStopped = false;
        agent.updateRotation = false;

        // Allow enough time to finish charge and prevent it from being stuck
        float distance = Vector3.Distance(
            boss.transform.position,
            chargeTarget
        );

        stateTimer =
            distance / Mathf.Max(chargeSpeed, 0.1f) + 1.5f;

        if (!SetChargeDestination())
        {
            BeginRecovery();
            return;
        }

        Debug.Log("Military Boss: Charging!");

        // TODO: Charge animation
    }

    private void UpdateCharge(Transform player)
    {
        Vector3 currentPosition = boss.transform.position;

        // Check distance swept between frames 
        // Prevents fast charge from passing through player unnoticed
        CheckPlayerHit(
            player,
            previousPosition,
            currentPosition
        );

        previousPosition = currentPosition;
        stateTimer -= Time.deltaTime;

        float distance = Vector3.Distance(
            currentPosition,
            chargeTarget
        );

        if (distance <=
            Mathf.Max(agent.stoppingDistance, 0.6f) ||
            stateTimer <= 0f)
        {
            BeginRecovery();
            return;
        }

        // Stop if new obstacle blocks charge route
        if (agent.Raycast(chargeTarget, out _))
        {
            BeginRecovery();
            return;
        }

        // Restore charge path if route was cleared during pause
        if (agent.isStopped ||
            (!agent.hasPath && !agent.pathPending))
        {
            if (!SetChargeDestination())
            {
                BeginRecovery();
                return;
            }
        }

        if (!agent.pathPending &&
            agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            BeginRecovery();
        }
    }

    private bool SetChargeDestination()
    {
        if (!CanNavigate())
        {
            return false;
        }

        agent.speed = chargeSpeed;
        agent.isStopped = false;

        return agent.SetDestination(chargeTarget);
    }

    private void CheckPlayerHit(
        Transform player,
        Vector3 start,
        Vector3 end)
    {
        // Player can only damaged once per charge
        if (hasHitPlayer)
        {
            return;
        }

        if (Mathf.Abs(player.position.y - end.y) > 2f)
        {
            return;
        }

        Vector3 playerPosition = player.position;

        start.y = 0f;
        end.y = 0f;
        playerPosition.y = 0f;

        Vector3 movement = end - start;

        float t = 0f;

        if (movement.sqrMagnitude > 0.001f)
        {
            t = Mathf.Clamp01(
                Vector3.Dot(
                    playerPosition - start,
                    movement
                ) / movement.sqrMagnitude
            );
        }

        Vector3 closestPoint = start + movement * t;

        if (Vector3.Distance(
            closestPoint,
            playerPosition) > hitRadius)
        {
            return;
        }

        HealthTracker playerHealth =
            player.GetComponentInParent<HealthTracker>();

        if (playerHealth == null)
        {
            playerHealth =
                player.GetComponentInChildren<HealthTracker>();
        }

        if (playerHealth == null ||
            playerHealth.isDead ||
            playerHealth == boss.Health)
        {
            return;
        }

        hasHitPlayer = true;

        playerHealth.TakeDamage(chargeDamage);

        // Knock player away from the charge impact
        Knockback.Apply(
            playerHealth,
            closestPoint,
            10f,
            2f
        );

        Debug.Log(
            "Military Boss: Charge hit player for " +
            chargeDamage + " damage."
        );
    }

    private void BeginRecovery()
    {
        boss.StopMovement();

        // Restore normal movement settings
        agent.stoppingDistance = originalStoppingDistance;
        agent.speed = boss.EnragedSpeed;

        currentState = ChargeState.Recovery;
        stateTimer = recoveryTime;

        Debug.Log("Military Boss: Recovering from charge.");

        // TODO: Charge recovery animation
    }

    private void UpdateRecovery()
    {
        boss.StopMovement();

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            currentState = ChargeState.Idle;
            cooldownTimer = chargeCooldown;

            agent.updateRotation = true;

            Debug.Log("Military Boss: Charge finished.");
        }
    }

    private void FaceChargeTarget()
    {
        Vector3 direction =
            chargeTarget - boss.transform.position;

        direction.y = 0f;

        agent.updateRotation = false;

        if (direction.sqrMagnitude > 0.001f)
        {
            boss.transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }

    private bool CanNavigate()
    {
        return agent != null &&
            agent.isActiveAndEnabled &&
            agent.isOnNavMesh;
    }

    public void Cancel()
    {
        bool wasActive = IsActive;

        currentState = ChargeState.Idle;

        boss.StopMovement();

        if (agent != null)
        {
            if (wasActive)
            {
                agent.stoppingDistance = originalStoppingDistance;
            }

            agent.speed = boss.EnragedSpeed;
            agent.updateRotation = true;
        }
    }
}