using UnityEngine;

public class EquipmentPickup : Pickup
{
    [SerializeField] private EquipmentType equipment;

    public static EquipmentPickup CreateRandEquipmentPickup(System.Random randGen, EquipmentPickup basePrefab, Vector3 position)
    {
        // create new equipment pickup using random system
        EquipmentPickup pickup = Instantiate(basePrefab, position, Quaternion.identity);
        pickup.equipment = EquipmentHelpers.GetNextEquipmentManaged(randGen);

        return pickup;
    }

    protected override void RegisterPickup(PlayerInventory inventory)
    {
        inventory.statsManager.RegisterEquipment(equipment);
    }
}