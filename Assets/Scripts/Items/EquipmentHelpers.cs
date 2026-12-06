using System;
using System.Collections.Generic;
using System.Linq;

public enum EquipmentType
{
    NONE = 0,
    ENERGY_SURGE = 1
}

public class EquipmentHelpers 
{
    public static readonly HashSet<EquipmentType> retrivedItems = new HashSet<EquipmentType>();
    public static readonly EquipmentType[] equipmentOptions = new EquipmentType[] { EquipmentType.ENERGY_SURGE };

    public static T GetRandWithExclusions<T>(Random randGen, T[] options, HashSet<T> disallowed)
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