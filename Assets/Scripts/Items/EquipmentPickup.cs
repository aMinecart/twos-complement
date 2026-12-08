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
        EquipmentType generatedEquipment = EquipmentHelpers.GetNextEquipmentManaged(randGen);
        if (generatedEquipment == EquipmentType.NONE)
        {
            return null;
        }
        
        // create pickup for user to interact with
        EquipmentPickup pickup = Instantiate(basePrefab, position, Quaternion.identity);
        pickup.equipment = generatedEquipment;

        // spawn equipment model
        Instantiate(equipmentModels[(int)pickup.equipment - 1], position, Quaternion.identity).transform.parent = pickup.transform;

        return pickup;
    }

    protected override void RegisterPickup(PlayerInventory inventory)
    {
        inventory.statsManager.RegisterEquipment(equipment);
    }
}