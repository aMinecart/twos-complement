using UnityEngine;

// the actual weapon class only needs to override the Shoot and ReloadCoroutine methods,
// making creating new weapons much easier
public class Pistol : RangedWeapon
{
    // Fire gun check if it hits smth 
    protected override void Shoot()
    {
        currentAmmo--;
        Debug.Log("Ammo: " + currentAmmo + "/" + magazineSize);

        // Shoot a ray forward from firing origin
        float damageDealt = WeaponComponents.FireSingleHitscan(
            firingOriginTransform,
            ownerHealth,
            damage,
            range,
            closeRangeBuffed: ownerStats != null && ownerStats.give_weak_point_buff
        );

        // submit request to owner health for regeneration based on damage dealt
        if (damageDealt > 0)
        {
            ownerHealth.RequestLifesteal(damageDealt);
        }
    }
}