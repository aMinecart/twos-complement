using UnityEngine;

// Rapid-fire plasma weapon that overheats after sustained use
public class HeavyPulseCannon : RangedWeapon
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 30f;

    [Header("Overheat Settings")]
    [SerializeField, Min(1f)]
    private float maxHeat = 100f;

    [SerializeField, Min(0.01f)]
    private float heatPerShot = 2f;

    private float currentHeat;
    private bool isOverheated;

    public float CurrentHeat => currentHeat;
    public float MaxHeat => maxHeat;

    public float HeatPercentage =>
        Mathf.Clamp01(currentHeat / Mathf.Max(maxHeat, 1f));

    public bool IsOverheated => isOverheated;

    public override CrosshairStyle Style =>
        CrosshairStyle.Ring;

    public override bool IsCrosshairDimmed =>
        base.IsCrosshairDimmed || isOverheated;

    public override bool Attack()
    {
        if (isOverheated ||
            projectilePrefab == null ||
            projectilePrefab.GetComponent<Projectile>() == null ||
            (ownerHealth != null && ownerHealth.isDead))
        {
            return false;
        }

        return base.Attack();
    }

    protected override void Shoot()
    {
        WeaponComponents.FireProjectile(
            firingOriginTransform,
            projectilePrefab,
            ownerHealth,
            damage,
            projectileSpeed,
            range
        );

        currentAmmo--;

        // Increase heat for every projectile fired
        currentHeat = Mathf.Min(
            currentHeat + heatPerShot,
            maxHeat
        );

        Debug.Log(
            "Pulse Cannon Heat: " +
            currentHeat + "/" + maxHeat
        );

        if (currentHeat >= maxHeat)
        {
            Overheat();
        }
    }

    private void Overheat()
    {
        if (isOverheated)
            return;

        isOverheated = true;

        Debug.Log(
            "Heavy Pulse Cannon overheated!"
        );
    }

    public override void Reload()
    {
        if (isOverheated ||
            (ownerHealth != null && ownerHealth.isDead))
        {
            return;
        }

        base.Reload();
    }

    // Reset only when starting a new fight or
    // implementing a reusable player version
    public void ResetHeat()
    {
        currentHeat = 0f;
        isOverheated = false;
    }
}
