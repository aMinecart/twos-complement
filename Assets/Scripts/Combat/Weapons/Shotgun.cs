using UnityEngine;

// Shotgun fires multiple pellets in a spread 
public class Shotgun : RangedWeapon
{
    [SerializeField] private int pelletCount;
    [SerializeField] private float spreadAngle;

    public override float CrosshairSpreadAngle => spreadAngle;
    public override float CrosshairFireKick => 16f;
    
    // Fire pallets
    protected override void Shoot()
    {
        currentAmmo--;
        Debug.Log("Shotgun Ammo: " + currentAmmo + "/" + magazineSize);

        float damageDealt = WeaponComponents.FireSprayHitscan(
            firingOriginTransform,
            ownerHealth,
            damage,
            range,
            pelletCount,
            spreadAngle,
            closeRangeBuffed: ownerStats != null && ownerStats.give_weak_point_buff
        );

        // submit request to owner health for regeneration based on damage dealt
        if (damageDealt > 0)
        {
            ownerHealth.RequestLifesteal(damageDealt);
        }
    }
}