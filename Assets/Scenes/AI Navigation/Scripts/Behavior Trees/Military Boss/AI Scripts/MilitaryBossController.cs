using UnityEngine;
using UnityEngine.AI;

// Combat phases 
public enum MilitaryBossPhase
{
    Commander,
    Overdrive,
    Enraged
}

// Handles phase transitions, weapon switching, movement settings, and death behavior
[RequireComponent(typeof(HealthTracker))]
[RequireComponent(typeof(NavMeshAgent))]
public class MilitaryBossController : MonoBehaviour
{
    [Header("Weapons")]
    [SerializeField] private HeavyPlasmaRifle plasmaRifle;
    [SerializeField] private HeavyPulseCannon pulseCannon;
    [SerializeField] private MeleeWeapon claws;

    [Header("Attack Effects")]
    [SerializeField] private GameObject groundSlamIndicator;
    public GameObject GroundSlamIndicator => groundSlamIndicator;

    [Header("Phase Settings")]
    [SerializeField, Range(0.01f, 1f)]
    private float overdriveHealthThreshold = 0.7f;

    [SerializeField] private float spinUpTime = 1.5f;
    [SerializeField] private float overheatRecoveryTime = 2f;

    [Header("Movement Settings")]
    [SerializeField] private float commanderSpeed = 2.5f;
    [SerializeField] private float overdriveSpeed = 1f;
    [SerializeField] private float enragedSpeed = 4.5f;

    // Testing
    [Header("Current Status")]
    [SerializeField] private MilitaryBossPhase currentPhase;
    [SerializeField] private bool isSpinningUp;
    [SerializeField] private bool isRecovering;
    [SerializeField] private float phaseTimer;

    private HealthTracker health;
    private NavMeshAgent agent;

    // Allows behavior tree nodes to access the boss's current phase, weapons, and components
    public MilitaryBossPhase CurrentPhase => currentPhase;

    public HeavyPlasmaRifle PlasmaRifle => plasmaRifle;
    public HeavyPulseCannon PulseCannon => pulseCannon;
    public MeleeWeapon Claws => claws;

    public HealthTracker Health => health;
    public NavMeshAgent Agent => agent;

    public bool IsSpinningUp => isSpinningUp;
    public bool IsRecovering => isRecovering;

    public float CommanderSpeed => commanderSpeed;
    public float OverdriveSpeed => overdriveSpeed;
    public float EnragedSpeed => enragedSpeed;

    public bool IsDead =>
        health == null || health.isDead;

    // Prevents behavior 
    public bool CanAct =>
        !IsDead &&
        GameManager.instance != null &&
        GameManager.instance.CurrentState ==
            GameManager.GameState.Playing;

    private void Awake()
    {
        health = GetComponent<HealthTracker>();
        agent = GetComponent<NavMeshAgent>();

        // Three required weapons 
        if (plasmaRifle == null ||
            pulseCannon == null ||
            claws == null)
        {
            Debug.LogError(
                "Military Boss: Missing weapon references.",
                this
            );

            enabled = false;
            return;
        }

        // Asign as weapon owner, prevents damage to self 
        plasmaRifle.Initialize(
            health,
            plasmaRifle.FiringOrigin
        );

        pulseCannon.Initialize(
            health,
            pulseCannon.FiringOrigin
        );

        claws.Initialize(
            health,
            claws.FiringOrigin
        );

        // Keep warning hidden until slam begins
        if (groundSlamIndicator != null)
        {
            groundSlamIndicator.SetActive(false);
        }

        // Boss starts fight in Commander mode
        EnterCommanderPhase();
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        if (!CanAct)
        {
            StopMovement();
            return;
        }

        switch (currentPhase)
        {
            case MilitaryBossPhase.Commander:
                UpdateCommanderPhase();
                break;

            case MilitaryBossPhase.Overdrive:
                UpdateOverdrivePhase();
                break;

            case MilitaryBossPhase.Enraged:
                break;
        }
    }

    private void UpdateCommanderPhase()
    {
        // Switch to pulse cannon when health reaches certain percentage of max health
        if (health.HealthPercentage <=
            overdriveHealthThreshold)
        {
            EnterOverdrivePhase();
        }
    }

    private void UpdateOverdrivePhase()
    {
        // Spin up before allowing continuous barrage
        if (isSpinningUp)
        {
            phaseTimer -= Time.deltaTime;

            if (phaseTimer <= 0f)
            {
                isSpinningUp = false;

                Debug.Log(
                    "Military Boss: Cannon ready to fire."
                );
            }

            return;
        }

        // Overheating triggers a one-time recovery timing before switch out of ranged combat
        if (pulseCannon.IsOverheated && !isRecovering)
        {
            isRecovering = true;
            phaseTimer = overheatRecoveryTime;

            StopMovement();

            Debug.Log(
                "Military Boss: Cannon overheated. Recovering."
            );

            return;
        }

        // Boss reamins vunarable before swtching to final phase
        if (isRecovering)
        {
            StopMovement();

            phaseTimer -= Time.deltaTime;

            if (phaseTimer <= 0f)
            {
                EnterEnragedPhase();
            }
        }
    }

    // Phase 1: ranged combat using the heavy plasma rifle
    private void EnterCommanderPhase()
    {
        currentPhase = MilitaryBossPhase.Commander;

        isSpinningUp = false;
        isRecovering = false;
        phaseTimer = 0f;

        SetActiveWeapon(plasmaRifle);

        agent.speed = commanderSpeed;

        Debug.Log("Military Boss: Commander Phase");
    }

    // Phase 2: sustained cannon fire until overheating
    private void EnterOverdrivePhase()
    {
        currentPhase = MilitaryBossPhase.Overdrive;

        isSpinningUp = true;
        isRecovering = false;
        phaseTimer = spinUpTime;

        SetActiveWeapon(pulseCannon);

        agent.speed = overdriveSpeed;

        // Restore automatic rotation when leaving commader phase
        agent.updateRotation = true;

        StopMovement();

        Debug.Log("Military Boss: Overdrive Phase");
        Debug.Log("Military Boss: Cannon spinning up...");
    }

    // Phase 3: faster movement and aggressive melee combat
    private void EnterEnragedPhase()
    {
        currentPhase = MilitaryBossPhase.Enraged;

        isSpinningUp = false;
        isRecovering = false;
        phaseTimer = 0f;

        SetActiveWeapon(claws);

        agent.speed = enragedSpeed;
        agent.updateRotation = true;

        Debug.Log("Military Boss: Enraged Phase");
    }

    // Ensures only the weapon related to current phase is active
    private void SetActiveWeapon(Weapon activeWeapon)
    {
        plasmaRifle.gameObject.SetActive(
            activeWeapon == plasmaRifle
        );

        pulseCannon.gameObject.SetActive(
            activeWeapon == pulseCannon
        );

        claws.gameObject.SetActive(
            activeWeapon == claws
        );
    }

    public void StopMovement()
    {
        if (agent != null &&
            agent.isActiveAndEnabled &&
            agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    private void HandleDeath()
    {
        StopMovement();

        // Remove warning if boss dies during wind-up
        if (groundSlamIndicator != null)
        {
            groundSlamIndicator.SetActive(false);
        }

        SetActiveWeapon(null);

        isSpinningUp = false;
        isRecovering = false;

        Debug.Log("Military Boss: Defeated");
    }
}
