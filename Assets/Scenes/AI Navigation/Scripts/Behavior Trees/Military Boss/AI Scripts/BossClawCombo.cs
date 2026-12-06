using UnityEngine;

// Handles double slash attack & recovery cooldown
public class BossClawCombo
{
    private readonly MilitaryBossController boss;
    private readonly MeleeWeapon claws;

    private readonly float slashInterval;
    private readonly float comboCooldown;

    private int completedSlashes;
    private float slashTimer;
    private float cooldownTimer;

    public bool IsAttacking { get; private set; }

    public bool CanAttack =>
        !IsAttacking && cooldownTimer <= 0f;

    public BossClawCombo(
        MilitaryBossController boss,
        float slashInterval,
        float comboCooldown)
    {
        this.boss = boss;
        this.slashInterval = slashInterval;
        this.comboCooldown = comboCooldown;

        claws = boss.Claws;
    }

    public void UpdateCooldown()
    {
        cooldownTimer = Mathf.Max(
            0f,
            cooldownTimer - Time.deltaTime
        );
    }

    public bool StartCombo()
    {
        if (!CanAttack || !boss.CanAct ||
            !claws.isActiveAndEnabled)
        {
            return false;
        }

        IsAttacking = true;
        completedSlashes = 0;
        slashTimer = 0f;

        boss.StopMovement();

        Debug.Log("Military Boss: Claw combo started.");

        return true;
    }

    public void Tick()
    {
        if (!IsAttacking)
        {
            return;
        }

        if (!boss.CanAct ||
            !claws.isActiveAndEnabled)
        {
            Cancel();
            return;
        }

        boss.StopMovement();

        slashTimer -= Time.deltaTime;

        if (slashTimer > 0f)
        {
            return;
        }

        // Reuse the existing melee weapon
        if (claws.Attack())
        {
            completedSlashes++;

            Debug.Log(
                "Military Boss: Claw slash " +
                completedSlashes + "/2"
            );

            // TODO: Trigger slash animation

            if (completedSlashes >= 2)
            {
                FinishCombo();
            }
            else
            {
                slashTimer = slashInterval;
            }
        }
    }

    private void FinishCombo()
    {
        IsAttacking = false;
        completedSlashes = 0;

        // Cooldown begins after second slash
        cooldownTimer = comboCooldown;

        Debug.Log("Military Boss: Claw combo finished.");
    }

    public void Cancel()
    {
        IsAttacking = false;
        completedSlashes = 0;
        slashTimer = 0f;
    }
}