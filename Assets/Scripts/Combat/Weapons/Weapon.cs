using System;
using Unity.VectorGraphics;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    // Stable identifier used by inventory and save system
    [SerializeField] private string weaponId;
    public string WeaponId => weaponId;
    
    // Determines whether the weapon is owned at the start of a run
    [SerializeField] private bool ownedAtStart = true;
    public bool OwnedAtStart => ownedAtStart;

    // Shared weapon stats
    [SerializeField] protected float damage;
    [SerializeField] protected float fireRate;
    [SerializeField] protected float range;

    [SerializeField] protected Transform firingOriginTransform; // Where attack starts
    [SerializeField] protected HealthTracker ownerHealth; // Character using weapon
    [SerializeField] protected StatsManager ownerStats; // Stats for character using weapon
    [SerializeField] protected GameObject weaponModel; // Model for the weapon
    public GameObject WeaponModel => weaponModel;
    [SerializeField] protected Animation weaponAnimation; //Weapon animation
    public Animation WeaponAnimation => weaponAnimation;
    [SerializeField] protected AudioSource weaponSound; //Weapon animation
    public AudioSource WeaponSound => weaponSound;
    [SerializeField] protected GameObject sceneCam; //Camera
    public GameObject SceneCam => sceneCam;


    //CROSSHAIR UI 
    public Transform FiringOrigin => firingOriginTransform; 
    public float Range => range; 
    public virtual CrosshairStyle Style => CrosshairStyle.Cross; 
    public virtual float CrosshairSpreadAngle => 0f; 
    public virtual float CrosshairFireKick => 8f; 
    public virtual bool IsCrosshairDimmed => false; 

    protected float nextAttackTime = 0f;

    //public static event Action AttackSuccess;
    //public static event Action EnemyHit;
    
    public void Initialize(HealthTracker owner, Transform origin)
    {
        ownerHealth = owner;
        if (firingOriginTransform == null)
        {
            firingOriginTransform = origin;
        }
    }

    public void ModifyFireRate(float multiplier)
    {
        Debug.Log($"Old weapon fire rate: {fireRate}");
        fireRate *= multiplier;
        Debug.Log($"New weapon fire rate: {fireRate}");
    }

    public void ModifyDamage(float multiplier)
    {
        Debug.Log($"Old weapon damage: {damage}");
        damage *= multiplier;
        Debug.Log($"New weapon damage: {damage}");
    }

    protected bool CanUseWeapon()
    {
        return isActiveAndEnabled &&
               GameManager.instance != null &&
               GameManager.instance.CurrentState == GameManager.GameState.Playing;
    }

    // Shared cooldown check
    protected bool CanAttack()
    {
        if (GameManager.instance != null && GameManager.instance.CurrentState != GameManager.GameState.Playing)
        {
            return false;
        }
        return CanUseWeapon() && Time.time >= nextAttackTime;
    }

    // Called by WeaponManager or enemy AI
    public abstract bool Attack();
    //public virtual bool Attack()
    //{
    //    if (CanAttack())
    //    {
    //        InvokeAttackSuccess();
    //        return true;
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //}

    // Optional for weapons that support reloading
    public virtual void Reload() { }

    //protected virtual void InvokeAttackSuccess()
    //{
    //    AttackSuccess?.Invoke();
    //}

    //protected virtual void InvokeEnemyHit()
    //{
    //    EnemyHit?.Invoke();
    //}

    public void ApplyStats(float newDamage, float newFireInterval, float newRange)
    {
        damage = newDamage; 
        fireRate = newFireInterval;
        range = newRange; 
    }


    //For moving the weapons with the camera
    void LateUpdate()
    {
        if(sceneCam != null)
        {
            transform.rotation = sceneCam.transform.rotation;
            transform.position = sceneCam.transform.position;
        }
    }
}