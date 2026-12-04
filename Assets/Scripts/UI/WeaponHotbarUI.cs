
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponHotbarUI : MonoBehaviour
{
    [Header("Weapon Manager")]
    [SerializeField] private WeaponManager weaponManager;

    [Header("Hotbar Slots")]
    [SerializeField] private Image[] slotImages = new Image[4];

    [Header("Slot Sprites")]
    [SerializeField] private Sprite normalSlot;
    [SerializeField] private Sprite selectedSlot;

    [Header("Weapon Icons")]
    [SerializeField] private Image[] weaponIcons = new Image[4];

    [SerializeField] private Sprite knifeIcon;
    [SerializeField] private Sprite pistolIcon;
    [SerializeField] private Sprite shotgunIcon;
    [SerializeField] private Sprite plasmaGunIcon;

    [Header("Empty Slot Symbols")]
    [SerializeField] private TMP_Text[] emptyPlusSigns = new TMP_Text[4];

    [Header("Weapon Name")]
    [SerializeField] private TMP_Text currentWeaponName;

    private void Update()
    {
        // Find the player's WeaponManager if one was not assigned.
        if (weaponManager == null)
        {
            weaponManager = FindFirstObjectByType<WeaponManager>();
        }

        UpdateHotbar();
    }

    private void UpdateHotbar()
    {
        // Display empty slots if no WeaponManager is found.
        if (weaponManager == null)
        {
            SetEmptyHotbar();
            return;
        }

        int selectedIndex = weaponManager.SelectedWeaponIndex;
        var equippedWeapons = weaponManager.EquippedWeapons;

        // Update each hotbar slot.
        for (int i = 0; i < slotImages.Length; i++)
        {
            bool hasWeapon =
                i < equippedWeapons.Count &&
                equippedWeapons[i] != null;

            // Update the silver/gold slot border.
            if (slotImages[i] != null)
            {
                bool isSelected = hasWeapon && i == selectedIndex;

                slotImages[i].sprite =
                    isSelected ? selectedSlot : normalSlot;
            }

            // Show a plus sign only when the slot is empty.
            if (i < emptyPlusSigns.Length && emptyPlusSigns[i] != null)
            {
                emptyPlusSigns[i].gameObject.SetActive(!hasWeapon);
            }

            // Update the weapon icon.
            if (i < weaponIcons.Length && weaponIcons[i] != null)
            {
                Sprite icon = null;

                if (hasWeapon)
                {
                    Weapon weapon = equippedWeapons[i];

                    // Identify the weapon by its serialized WeaponId.
                    string id = weapon.WeaponId?
                        .Trim()
                        .ToLowerInvariant();

                    switch (id)
                    {
                        case "knife":
                        case "meleeweapon":
                            icon = knifeIcon;
                            break;

                        case "pistol":
                            icon = pistolIcon;
                            break;

                        case "shotgun":
                            icon = shotgunIcon;
                            break;

                        case "plasmagun":
                            icon = plasmaGunIcon;
                            break;
                    }
                }

                weaponIcons[i].sprite = icon;
                weaponIcons[i].enabled = icon != null;

                if (icon != null)
                {
                    weaponIcons[i].preserveAspect = true;
                }
            }
        }

        // Update the selected weapon name.
        Weapon activeWeapon = weaponManager.ActiveWeapon;

        if (currentWeaponName != null)
        {
            if (activeWeapon == null)
            {
                currentWeaponName.text = "UNARMED";
            }
            else
            {
                string id = activeWeapon.WeaponId;

                // Use the weapon ID as the displayed name.
                if (!string.IsNullOrWhiteSpace(id))
                {
                    currentWeaponName.text =
                        id == "PlasmaGun"
                        ? "PLASMA GUN"
                        : id.ToUpperInvariant();
                }
                else
                {
                    currentWeaponName.text =
                        activeWeapon.GetType().Name.ToUpperInvariant();
                }
            }
        }
    }

    private void SetEmptyHotbar()
    {
        // Reset all slot borders.
        foreach (Image slot in slotImages)
        {
            if (slot != null)
            {
                slot.sprite = normalSlot;
            }
        }

        // Hide all weapon icons.
        foreach (Image icon in weaponIcons)
        {
            if (icon != null)
            {
                icon.sprite = null;
                icon.enabled = false;
            }
        }

        // Show plus signs in all empty slots.
        foreach (TMP_Text plusSign in emptyPlusSigns)
        {
            if (plusSign != null)
            {
                plusSign.gameObject.SetActive(true);
            }
        }

        // Reset the weapon name.
        if (currentWeaponName != null)
        {
            currentWeaponName.text = "UNARMED";
        }
    }
}