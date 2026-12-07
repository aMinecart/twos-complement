using UnityEngine;

// Rifle fires a single hitscan ray per shot
public class Rifle : RangedWeapon
{
    public override CrosshairStyle Style => CrosshairStyle.Cross;
    public override float CrosshairFireKick => 5f;

    protected override void Shoot()
    {
        currentAmmo--;
        Debug.Log("Rifle Ammo: " + currentAmmo + "/" + magazineSize);

        // Shoot a ray forward from the firing origin
        float damageDealt = WeaponComponents.FireSingleHitscan(
            firingOriginTransform,
            ownerHealth,
            damage,
            range
        );

        // submit request to owner health for regeneration based on damage dealt
        if (damageDealt > 0)
        {
            ownerHealth.RequestLifesteal(damageDealt);
        }
    }
}