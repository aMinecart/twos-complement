using System;
using System.Collections.Generic;

public enum EquipmentType
{
    NONE = 0,
    ENERGY_SURGER = 1, // energy buffs
    VOLATILE_AMMO = 2, // explode on kill
    SIPHONER = 3, // heal on enemy hit
    REINFORCEMENT_CIRCUIT = 4, // energy and speed on kill
    AUGMENTED_JOINTS = 5, // enable dash-jump
    WEAK_POINT_ANALYSER = 6, // bonus damage at close range
    //SPLIT_SHOT = 7,
    //RICOCHET = 8,
    //PENETRATING_AMMO = 9
}

public class EquipmentHelpers 
{
    public static readonly HashSet<EquipmentType> retrivedItems = new HashSet<EquipmentType>();
    public static readonly EquipmentType[] equipmentOptions = new EquipmentType[] {
        EquipmentType.ENERGY_SURGER,
        EquipmentType.VOLATILE_AMMO,
        EquipmentType.SIPHONER,
        EquipmentType.REINFORCEMENT_CIRCUIT,
        EquipmentType.AUGMENTED_JOINTS,
        EquipmentType.WEAK_POINT_ANALYSER
    };

    public static T GetRandWithExclusions<T>(Random randGen, T[] options, ISet<T> disallowed)
    {
        int selectedIndex = randGen.Next(options.Length);

        if (disallowed.Contains(options[selectedIndex]))
        {
            int startIndex = selectedIndex;

            do
            {
                selectedIndex = (selectedIndex + 1) % options.Length;
                if (selectedIndex == startIndex)
                {
                    break;
                }
            }
            while (disallowed.Contains(options[selectedIndex]));

            if (selectedIndex == startIndex)
            {
                return default;
            }
        }

        return options[selectedIndex];
    }

    private static EquipmentType GetNextEquipment(Random randGen, EquipmentType[] options, HashSet<EquipmentType> alreadyOwned)
    {
        return GetRandWithExclusions(randGen, options, alreadyOwned);
    }

    public static EquipmentType GetNextEquipmentManaged(Random randGen)
    {
        return GetNextEquipment(randGen, equipmentOptions, retrivedItems);
    }
}