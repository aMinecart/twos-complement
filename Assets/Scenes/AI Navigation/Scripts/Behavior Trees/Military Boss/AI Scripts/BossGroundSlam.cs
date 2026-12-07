using UnityEngine;

// Handles ground slam preparation, area damage, and recovery
public class BossGroundSlam
{
    private enum SlamState
    {
        Idle,
        WindUp,
        Recovery
    }

    private readonly MilitaryBossController boss;

    private readonly float slamDamage;
    private readonly float slamRadius;
    private readonly float windUpTime;
    private readonly float recoveryTime;
    private readonly float slamCooldown;

    private SlamState currentState = SlamState.Idle;

    private float stateTimer;
    private float cooldownTimer;

    public bool IsActive =>
        currentState != SlamState.Idle;

    public bool CanSlam =>
        !IsActive && cooldownTimer <= 0f;

    public BossGroundSlam(
        MilitaryBossController boss,
        float slamDamage,
        float slamRadius,
        float windUpTime,
        float recoveryTime,
        float slamCooldown)
    {
        this.boss = boss;
        this.slamDamage = slamDamage;
        this.slamRadius = slamRadius;
        this.windUpTime = windUpTime;
        this.recoveryTime = recoveryTime;
        this.slamCooldown = slamCooldown;
    }

    public void UpdateCooldown()
    {
        cooldownTimer = Mathf.Max(
            0f,
            cooldownTimer - Time.deltaTime
        );
    }

    public bool StartSlam()
    {
        if (!CanSlam || !boss.CanAct ||
            boss.CurrentPhase != MilitaryBossPhase.Enraged)
        {
            return false;
        }

        currentState = SlamState.WindUp;
        stateTimer = windUpTime;

        boss.StopMovement();
        SetIndicator(true);

        Debug.Log("Military Boss: Preparing ground slam.");

        // TODO: Slam wind-up animation/warning

        return true;
    }

    public void Tick(Transform player)
    {
        if (!IsActive)
        {
            return;
        }

        if (!boss.CanAct ||
            boss.CurrentPhase != MilitaryBossPhase.Enraged ||
            player == null)
        {
            Cancel();
            return;
        }

        // Keep boss at the same location throughout the attack
        boss.StopMovement();

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case SlamState.WindUp:

                if (stateTimer <= 0f)
                {
                    PerformSlam(player);
                    BeginRecovery();
                }

                break;

            case SlamState.Recovery:

                if (stateTimer <= 0f)
                {
                    FinishSlam();
                }

                break;
        }
    }

    private void PerformSlam(Transform player)
    {
        Debug.Log("Military Boss: Ground slam impact!");

        // TODO: Ground impact animation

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

        Vector3 offset =
            player.position - boss.transform.position;

        if (Mathf.Abs(offset.y) > 2f)
        {
            return;
        }

        // Check horizontal distance at moment of impact
        offset.y = 0f;

        if (offset.sqrMagnitude > slamRadius * slamRadius)
        {
            Debug.Log("Military Boss: Player dodged ground slam.");
            return;
        }

        if (!HasClearPath(player, playerHealth))
        {
            Debug.Log("Military Boss: Ground slam blocked.");
            return;
        }

        playerHealth.TakeDamage(slamDamage);

        // Push player outward and upward from the impact
        Knockback.Apply(
            playerHealth,
            boss.transform.position,
            8f,
            4f
        );

        Debug.Log(
            "Military Boss: Ground slam hit player for " +
            slamDamage + " damage."
        );
    }

    private bool HasClearPath(
        Transform player,
        HealthTracker playerHealth)
    {
        Vector3 origin =
            boss.transform.position + Vector3.up;

        Vector3 target =
            player.position + Vector3.up;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        if (distance <= 0.001f)
        {
            return true;
        }

        // Ignore the boss and player colliders
        // Still allows solid environmental obstacles to block damage
        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction.normalized,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            HealthTracker hitHealth =
                hit.collider.GetComponentInParent<HealthTracker>();

            if (hitHealth == boss.Health ||
                hitHealth == playerHealth)
            {
                continue;
            }

            if (hit.collider.transform.IsChildOf(boss.transform) ||
                hit.collider.transform.IsChildOf(player))
            {
                continue;
            }

            return false;
        }

        return true;
    }

    private void BeginRecovery()
    {
        currentState = SlamState.Recovery;
        stateTimer = recoveryTime;

        // Hide warning once impact occurs
        SetIndicator(false);

        boss.StopMovement();

        Debug.Log("Military Boss: Recovering from ground slam.");
    }

    private void FinishSlam()
    {
        currentState = SlamState.Idle;

        // Cooldown starts after recovery period
        cooldownTimer = slamCooldown;

        Debug.Log("Military Boss: Ground slam finished.");
    }

    private void SetIndicator(bool visible)
    {
        GameObject indicator = boss.GroundSlamIndicator;

        if (indicator == null)
            return;

        // Match the warning circle to the slam's damage radius
        float scale = slamRadius / 5f;

        indicator.transform.localScale =
            new Vector3(scale, scale, 1f);

        indicator.SetActive(visible);
    }

    public void Cancel()
    {
        currentState = SlamState.Idle;
        stateTimer = 0f;
        SetIndicator(false);

        boss.StopMovement();
    }
}