using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(HealthTracker))]
public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float speedDampTime = 0.1f;

    private NavMeshAgent agent;
    private HealthTracker health;
    private float previousHealth;

    private bool isDead;
    private bool isAttacking;
    private bool attackRequested;
    private bool hitReactionRequested;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int HitReactionHash =
        Animator.StringToHash("HitReaction");

    private static readonly int DeathHash =
        Animator.StringToHash("Death");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");

    private static readonly int IsAttackingHash =
        Animator.StringToHash("IsAttacking");

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<HealthTracker>();

        // Find the Animator on the character model
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator != null)
        {
            // Movement is controlled by the NavMeshAgent
            animator.applyRootMotion = false;
        }
    }

    private void OnEnable()
    {
        previousHealth = health.CurrentHealth;

        health.OnHealthChanged += HandleHealthChanged;
        health.OnDeath += PlayDeath;
    }

    private void OnDisable()
    {
        health.OnHealthChanged -= HandleHealthChanged;
        health.OnDeath -= PlayDeath;
    }

    private void Start()
    {
        previousHealth = health.CurrentHealth;
    }

    private void Update()
    {
        if (animator == null || isDead)
            return;

        AnimatorStateInfo currentState =
            animator.GetCurrentAnimatorStateInfo(0);

        // Clear requests once their animations begin
        if (currentState.IsName("Attack"))
        {
            attackRequested = false;
        }

        if (currentState.IsName("HitReaction"))
        {
            hitReactionRequested = false;
        }

        // Update locomotion based on actual movement speed
        float speed = 0f;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            // Stop movement during combat and hit reactions
            bool stopMovement =
                isAttacking ||
                IsPlayingState("Attack") ||
                IsPlayingState("HitReaction") ||
                hitReactionRequested;

            agent.isStopped = stopMovement;

            if (!stopMovement)
            {
                speed = agent.velocity.magnitude;
            }
        }

        animator.SetFloat(
            SpeedHash,
            speed,
            speedDampTime,
            Time.deltaTime
        );
    }

    // Check both the current and upcoming animation states
    private bool IsPlayingState(string stateName)
    {
        if (animator == null)
            return false;

        if (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
            return true;

        if (animator.IsInTransition(0))
        {
            return animator
                .GetNextAnimatorStateInfo(0)
                .IsName(stateName);
        }

        return false;
    }

    // Called by the behavior tree when combat range changes
    public void SetCombatState(bool inCombat)
    {
        if (animator == null || isDead || health.isDead)
            return;

        isAttacking = inCombat;

        animator.SetBool(IsAttackingHash, inCombat);

        if (!inCombat)
        {
            animator.ResetTrigger(AttackHash);
            attackRequested = false;
        }
    }

    // Only attack when the previous animation has finished
    public bool CanPlayAttack()
    {
        if (isDead || health.isDead)
            return false;

        if (animator == null)
            return true;

        return isAttacking &&
               !attackRequested &&
               !hitReactionRequested &&
               !animator.IsInTransition(0) &&
               animator.GetCurrentAnimatorStateInfo(0)
                       .IsName("CombatIdle");
    }

    // Called when the enemy successfully executes an attack
    public void PlayAttack()
    {
        if (animator == null || isDead || health.isDead)
            return;

        attackRequested = true;

        animator.SetTrigger(AttackHash);
    }

    // Detect damage without triggering reactions when healing
    private void HandleHealthChanged(
        float currentHealth,
        float maxHealth)
    {
        if (currentHealth < previousHealth &&
            currentHealth > 0f &&
            !isDead)
        {
            PlayHitReaction();
        }

        previousHealth = currentHealth;
    }

    private void PlayHitReaction()
    {
        if (animator == null || isDead || health.isDead)
            return;

        // Allow the current hit reaction to finish
        if (hitReactionRequested ||
            IsPlayingState("HitReaction"))
        {
            return;
        }

        // Cancel any pending attack animation
        animator.ResetTrigger(AttackHash);
        attackRequested = false;

        hitReactionRequested = true;

        animator.SetTrigger(HitReactionHash);
    }

    public void PlayDeath()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;
        attackRequested = false;
        hitReactionRequested = false;

        // Stop navigation when the enemy dies
        if (agent != null && agent.enabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            agent.enabled = false;
        }

        if (animator == null)
            return;

        // Prevent other animations from interrupting death
        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(HitReactionHash);

        animator.SetFloat(SpeedHash, 0f);
        animator.SetBool(IsAttackingHash, false);
        animator.SetBool(IsDeadHash, true);
        animator.SetTrigger(DeathHash);
    }
}