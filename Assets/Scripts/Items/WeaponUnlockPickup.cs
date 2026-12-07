using UnityEngine;

// Unlocks a weapon already configured on player
public class WeaponUnlockPickup : Pickup
{
    [SerializeField] private string weaponId;

    private bool collected;

    protected override void OnTriggerEnter(Collider collider)
    {
        if (collected || !collider.CompareTag("Player"))
            return;

        if (!collider.TryGetComponent<PlayerInventory>(out var inventory))
            return;

        if (inventory.weaponManager == null)
            return;

        // Only remove the pickup if the weapon was found
        if (TryUnlockWeapon(inventory))
        {
            collected = true;
            Destroy(gameObject);
        }
    }

    protected override void RegisterPickup(PlayerInventory inventory)
    {
        TryUnlockWeapon(inventory);
    }

    private bool TryUnlockWeapon(PlayerInventory inventory)
    {
        WeaponManager manager = inventory.weaponManager;

        Weapon[] availableWeapons =
            manager.GetComponentsInChildren<Weapon>(true);

        foreach (Weapon weapon in availableWeapons)
        {
            if (weapon.WeaponId != weaponId)
                continue;

            // Prevent duplicate weapons in inventory
            if (manager.HasWeapon(weapon))
            {
                Debug.Log("Weapon already owned: " + weaponId);
                return true;
            }

            manager.AddWeapon(weapon);

            if (weapon.WeaponModel != null)
                weapon.WeaponModel.SetActive(false);

            // Assign the unlocked weapon to an available hotbar slot
            manager.EquipWeapon(weapon);

            Debug.Log("Weapon unlocked: " + weaponId);
            return true;
        }

        Debug.LogWarning("Pickup weapon not found: " + weaponId);
        return false;
    }
}