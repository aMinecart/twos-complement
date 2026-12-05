using UnityEngine;

public class StatsManager : MonoBehaviour
{
    private PlayerManager playerManager;

    // player physics values
    public float gravity_accel { get; set; } = PlayerPhysics.BASE_GRAVITY_ACCEL;
    public float friction_rate { get; set; } = PlayerPhysics.BASE_FRICTION_RATE;
    public float accel_rate { get; set; } = PlayerPhysics.BASE_ACCEL_RATE;
    public float max_move_speed { get; set; } = PlayerPhysics.BASE_MAX_SPEED;
    public float min_stop_speed { get; set; } = PlayerPhysics.BASE_MIN_STOP_SPEED;
    public float air_reduction_factor { get; set; } = PlayerPhysics.BASE_AIR_REDUCTION_FACTOR;
    public float crouch_speed_penalty { get; set; } = PlayerPhysics.BASE_CROUCH_SPEED_PENALTY;
    public float gravity_multiplier { get; set; } = PlayerPhysics.BASE_GRAVITY_MULTIPLIER;
    public float jump_height { get; set; } = PlayerPhysics.BASE_JUMP_HEIGHT;
    public float air_jump_strength_bonus { get; set; } = PlayerPhysics.BASE_AIR_JUMP_STRENGTH_BONUS;
    public float float_strength { get; set; } = PlayerPhysics.BASE_FLOAT_STRENGTH;
    public float dash_speed { get; set; } = PlayerPhysics.BASE_DASH_SPEED;
    public float max_dash_speed { get; set; } = PlayerPhysics.BASE_MAX_DASH_SPEED;
    public float dash_distance { get; set; } = PlayerPhysics.BASE_DASH_DISTANCE;
    public float min_slide_speed { get; set; } = PlayerPhysics.BASE_MIN_SLIDE_SPEED;
    public float slide_friction_multiplier { get; set; } = PlayerPhysics.BASE_SLIDE_FRICTION_MULTIPLIER;
    public float max_slide_turn_radians { get; set; } = PlayerPhysics.BASE_MAX_SLIDE_TURN_RADIANS;

    // player control values
    public float look_sensitivity { get; set; } = 0.1f;
    public float vert_look_range_degrees { get; set; } = 115.0f;

    // player movement restriction values
    public int maxAirJumps { get; private set; } = 1;
    public int maxAirDashes { get; private set; } = 1;
    public int maxEnergy { get; set; } = 3;
    public float energyRegenTime { get; set; } = 4.0f;

    // multiplicative player bonus stats
    public float fire_rate_multiplier { get; set; } = 1.0f;
    // public float global_cooldown_multiplier { get; set; } = 1.0f;
    // public float max_ammo_multiplier { get; set; } = 1.0f;
    public float weapon_damage_multiplier { get; set; } = 1.0f;

    // additive player bonus stats
    public int max_health_bonus { get; set; } = 0;
    public float move_speed_bonus { get; set; } = 0.0f;

    // percentage-based player bonus stats
    public float damage_resist_proportion { get; set; } = 0.0f;

    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
    }

    // applies the given buff type and value to the player
    public void ApplyBuff(BuffType buffType, float buffValue)
    {
        print($"Applying {buffType} of amount {buffValue} to player");

        switch (buffType)
        {
            case BuffType.FIRE_RATE:
            {
                float oldFireRateMultiplier = fire_rate_multiplier; // save old fire rate multiplier
                fire_rate_multiplier -= buffValue; // record new fire rate multiplier

                foreach (Weapon weapon in playerManager.inventory.weaponManager.OwnedWeapons)
                {
                    if (weapon == null)
                    {
                        continue;
                    }

                    // decrease weapon's fire rate by a percentage of (100 * buffValue)
                    weapon.ModifyFireRate(fire_rate_multiplier / oldFireRateMultiplier);
                }
                
                break;
            }

            //case BuffType.COOLDOWN:
            //    global_cooldown_multiplier -= buffValue;
            //    break;

            //case BuffType.MAX_AMMO:
            //    max_ammo_multiplier += buffValue;
            //    break;
            
            case BuffType.DAMAGE:
            {
                float oldDamageMultiplier = weapon_damage_multiplier; // save old weapon damage multiplier
                weapon_damage_multiplier += buffValue; // record new weapon damage multiplier
                foreach (Weapon weapon in playerManager.inventory.weaponManager.OwnedWeapons)
                {
                    if (weapon == null)
                    {
                        continue;
                    }

                    // increase weapon's damage by a percentage of (100 * buffValue)
                    weapon.ModifyDamage(weapon_damage_multiplier / oldDamageMultiplier);
                }

                break;
            }

            case BuffType.DAMAGE_RESIST:
                damage_resist_proportion += buffValue; // record player damage resist bonus
                playerManager.healthTracker.AddResistance(buffValue); // increase player damage resistance
                break;

            case BuffType.MAX_HEALTH:
                max_health_bonus += (int)buffValue; // record player health bonus
                playerManager.healthTracker.AddMaxHealth((int)buffValue); // increase player max health
                break;

            case BuffType.MOVE_SPEED:
                move_speed_bonus += buffValue; // record player speed bonus
                max_move_speed += buffValue; // increase player move speed
                break;

            default:
                Debug.LogError($"Stats manager unable to handle buff of type {buffType}");
                break;
        }
    }
}