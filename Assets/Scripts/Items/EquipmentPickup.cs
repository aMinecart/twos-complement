using System;
using UnityEngine;

public class EquipmentPickup : Pickup
{
    public static GameObject[] equipmentModels;

    [SerializeField] private EquipmentType equipment;
    [SerializeField] private GameObject[] tempMeshHolder;

    void Awake()
    {
        equipmentModels = (GameObject[])tempMeshHolder.Clone();
    }

    public static EquipmentPickup CreateRandEquipmentPickup(System.Random randGen, EquipmentPickup basePrefab, Vector3 position)
    {
        // create new equipment pickup using random system
        EquipmentPickup pickup = Instantiate(basePrefab, position, Quaternion.identity);
        pickup.equipment = EquipmentHelpers.GetNextEquipmentManaged(randGen);
        Instantiate(equipmentModels[(int)pickup.equipment - 1], position, Quaternion.identity).transform.parent = pickup.transform;

        return pickup;
    }

    protected override void RegisterPickup(PlayerInventory inventory)
    {
        inventory.statsManager.RegisterEquipment(equipment);
    }
}