using System.Collections;
using UnityEngine;

// Heavy plasma rifle with burst and suppression firing modes
public class HeavyPlasmaRifle : RangedWeapon
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 25f;

    [Header("Burst Settings")]
    [SerializeField, Min(1)] private int burstSize = 3;
    [SerializeField, Min(0.01f)]
    private float burstShotInterval = 0.15f;

    [Header("Suppression Settings")]
    [SerializeField, Min(1)]
    private int suppressionProjectileCount = 5;

    [SerializeField, Range(0f, 180f)]
    private float suppressionSpreadAngle = 60f;

    [SerializeField, Min(0f)]
    private float suppressionCooldown = 6f;

    private bool isBursting;
    private float nextSuppressionTime;

    public bool IsBursting => isBursting;

    public override CrosshairStyle Style =>
        CrosshairStyle.Ring;

    public override bool IsCrosshairDimmed =>
        base.IsCrosshairDimmed || isBursting;

    private bool CanFireProjectile()
    {
        return CanUseWeapon() &&
               firingOriginTransform != null &&
               projectilePrefab != null &&
               projectilePrefab.GetComponent<Projectile>() != null &&
               currentAmmo > 0 &&
               !isReloading &&
               (ownerHealth == null || !ownerHealth.isDead);
    }

    // Checks if suppression fire is available
    public bool CanSuppress =>
        CanFireProjectile() &&
        CanAttack() &&
        !isBursting &&
        currentAmmo >= suppressionProjectileCount &&
        Time.time >= nextSuppressionTime;

    // Default attack fires a burst
    public override bool Attack()
    {
        if (!CanFireProjectile() ||
            !CanAttack() ||
            isBursting)
        {
            return false;
        }

        Shoot();
        return true;
    }

    protected override void Shoot()
    {
        StartCoroutine(FireBurst());
    }

    private IEnumerator FireBurst()
    {
        isBursting = true;

        int shots = Mathf.Min(burstSize, currentAmmo);

        Debug.Log("Heavy Plasma Rifle: Burst Fire");

        for (int i = 0; i < shots; i++)
        {
            if (!CanFireProjectile())
                break;

            FireProjectile(0f);

            if (WeaponAnimation != null)
                WeaponAnimation.Play();

            if (WeaponSound != null)
                WeaponSound.Play();

            if (i < shots - 1)
            {
                float elapsed = 0f;

                while (elapsed < burstShotInterval)
                {
                    if (!CanFireProjectile())
                    {
                        FinishBurst();
                        yield break;
                    }

                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }
        }

        FinishBurst();
    }

    private void FinishBurst()
    {
        isBursting = false;

        // Cooldown starts after the burst finishes
        nextAttackTime = Time.time + fireRate;
    }

    // Special attack fires a fan of plasma projectiles
    public bool SuppressionFire()
    {
        if (!CanSuppress)
            return false;

        for (int i = 0; i < suppressionProjectileCount; i++)
        {
            float angle = 0f;

            if (suppressionProjectileCount > 1)
            {
                angle = Mathf.Lerp(
                    -suppressionSpreadAngle / 2f,
                    suppressionSpreadAngle / 2f,
                    (float)i /
                    (suppressionProjectileCount - 1)
                );
            }

            FireProjectile(angle);
        }

        nextSuppressionTime =
            Time.time + suppressionCooldown;

        nextAttackTime =
            Time.time + fireRate;

        if (WeaponAnimation != null)
            WeaponAnimation.Play();

        if (WeaponSound != null)
            WeaponSound.Play();

        Debug.Log("Heavy Plasma Rifle: Suppression Fire");

        return true;
    }

    private void FireProjectile(float angle)
    {
        Quaternion originalRotation =
            firingOriginTransform.rotation;

        try
        {
            firingOriginTransform.rotation =
                Quaternion.AngleAxis(angle, Vector3.up) *
                originalRotation;

            WeaponComponents.FireProjectile(
                firingOriginTransform,
                projectilePrefab,
                ownerHealth,
                damage,
                projectileSpeed,
                range
            );

            currentAmmo--;
        }
        finally
        {
            firingOriginTransform.rotation =
                originalRotation;
        }
    }

    public override void Reload()
    {
        // Cannot reload while firing a burst
        if (isBursting ||
            (ownerHealth != null && ownerHealth.isDead))
        {
            return;
        }

        base.Reload();
    }

    protected new void OnDisable()
    {
        // Cancel any active burst or reload
        base.OnDisable();

        if (isBursting)
            FinishBurst();
    }
}