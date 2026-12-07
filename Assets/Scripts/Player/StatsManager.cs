using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    private PlayerManager playerManager;
    private HashSet<EquipmentType> equipmentList = new HashSet<EquipmentType>();

    // player physics values
    public float gravity_accel { get; private set; } = PlayerPhysics.BASE_GRAVITY_ACCEL;
    public float friction_rate { get; private set; } = PlayerPhysics.BASE_FRICTION_RATE;
    public float accel_rate { get; private set; } = PlayerPhysics.BASE_ACCEL_RATE;
    public float max_move_speed { get; private set; } = PlayerPhysics.BASE_MAX_SPEED;
    public float min_stop_speed { get; private set; } = PlayerPhysics.BASE_MIN_STOP_SPEED;
    public float air_reduction_factor { get; private set; } = PlayerPhysics.BASE_AIR_REDUCTION_FACTOR;
    public float crouch_speed_penalty { get; private set; } = PlayerPhysics.BASE_CROUCH_SPEED_PENALTY;
    public float gravity_multiplier { get; private set; } = PlayerPhysics.BASE_GRAVITY_MULTIPLIER;
    public float jump_height { get; private set; } = PlayerPhysics.BASE_JUMP_HEIGHT;
    public float air_jump_strength_bonus { get; private set; } = PlayerPhysics.BASE_AIR_JUMP_STRENGTH_BONUS;
    public float float_strength { get; private set; } = PlayerPhysics.BASE_FLOAT_STRENGTH;
    public float dash_speed { get; private set; } = PlayerPhysics.BASE_DASH_SPEED;
    public float max_dash_speed { get; private set; } = PlayerPhysics.BASE_MAX_DASH_SPEED;
    public float dash_distance { get; private set; } = PlayerPhysics.BASE_DASH_DISTANCE;
    public float min_slide_speed { get; private set; } = PlayerPhysics.BASE_MIN_SLIDE_SPEED;
    public float slide_friction_multiplier { get; private set; } = PlayerPhysics.BASE_SLIDE_FRICTION_MULTIPLIER;
    public float max_slide_turn_radians { get; private set; } = PlayerPhysics.BASE_MAX_SLIDE_TURN_RADIANS;

    // player control values
    public float look_sensitivity { get; private set; } = 0.1f;
    public float vert_look_range_degrees { get; private set; } = 115.0f;

    // player movement restriction values
    public int max_energy { get; private set; } = 2;
    public float energy_regen_time { get; private set; } = 4.0f; // may increase to 4.5f
    public float slide_tolerance { get; private set; } = 0.15f;
    public int max_air_jumps { get; private set; } = 1;
    public int max_air_dashes { get; private set; } = 1;
    public bool dash_jump_enabled { get; private set; } = false;
    public float dash_jump_window_start { get; private set; } = 0.3f;
    public float dash_jump_window_duration { get; private set; } = 0.3f;

    // multiplicative player bonus stats
    public float fire_rate_multiplier { get; private set; } = 1.0f;
    // public float global_cooldown_multiplier { get; set; } = 1.0f;
    // public float max_ammo_multiplier { get; set; } = 1.0f;
    public float weapon_damage_multiplier { get; private set; } = 1.0f;

    // additive player bonus stats
    public int max_health_bonus { get; private set; } = 0;
    public float move_speed_bonus { get; private set; } = 0.0f;

    // percentage-based player bonus stats
    public float damage_resist_proportion { get; private set; } = 0.0f;

    // item control values
    public float reinforcement_buff_duration { get; private set; } = 1.05f;
    public float reinforcement_speed_multiplier { get; private set; } = 1.4f;
    public bool give_weak_point_buff { get; private set; } = false;

    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
    }

    private void TriggerReinforcement()
    {
        playerManager.movementController.RestoreEnergy(1);

        StartCoroutine(ResetMaxSpeed(Time.time, reinforcement_buff_duration, max_move_speed));
        max_move_speed *= reinforcement_speed_multiplier;
    }

    private IEnumerator ResetMaxSpeed(float startTime, float duration, float value)
    {
        float endTime = startTime + duration;
        float tolerance = 100 * Mathf.Epsilon;

        while (Time.time + tolerance < endTime)
        {
            // push back endTime if the game is paused
            if (GameManager.instance.CurrentState != GameManager.GameState.Playing)
            {
                endTime += Time.deltaTime;
            }

            yield return null;
        }

        max_move_speed = value;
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

    public void RegisterEquipment(EquipmentType equipment)
    {
        if (equipment == EquipmentType.NONE)
        {
            // exit early
            Debug.LogError($"Player received equipment of invalid type {equipment}");
            return;
        }

        // verify player does not already own equipment
        if (equipmentList.Contains(equipment))
        {
            // exit early
            Debug.LogError($"Player received equipment of type {equipment} that they already owned");
            return;
        }
        
        equipmentList.Add(equipment); // log equipment into the player's inventory
        EquipmentHelpers.retrivedItems.Add(equipment); // log equipment into global item tracking set

        // apply equipment effects
        switch (equipment)
        {
            case EquipmentType.ENERGY_SURGER:
                max_energy += 2; // increase player's maximum energy by two
                energy_regen_time *= 0.82f; // decrease player's time to regenerate energy by 18%
                playerManager.movementController.RequestEnergyRegen(); // start regenerating missing energy if needed
                break;

            case EquipmentType.VOLATILE_AMMO:
                GameManager.instance.SetExplodeOnKill(true); // set global flag requesting enemies to explode on death
                break;

            case EquipmentType.SIPHONER:
                playerManager.healthTracker.EnableLifesteal(); // allow player to regenerate health from damage dealt
                break;

            case EquipmentType.REINFORCEMENT_CIRCUIT:
                PlayerReference.EnemyDied += TriggerReinforcement; // give player stamina reset and speed boost enemy death
                break;

            case EquipmentType.AUGMENTED_JOINTS:
                dash_jump_enabled = true; // enable dash jumping
                break;

            case EquipmentType.WEAK_POINT_ANALYSER:
                give_weak_point_buff = true; // enable close quarters damage buff
                break;

            default:
                Debug.LogError($"Stats manager unable to handle equipment of type {equipment}");
                break;
        }

        print($"{equipment} equipped");
    }
}