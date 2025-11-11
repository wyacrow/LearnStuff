using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class WeaponManager
{
    [SerializeField]
    private WeaponSlot leftHandSlot;
    [SerializeField]
    private WeaponSlot rightHandSlot;
    [SerializeField]
    private Weapon currentWeapon;
    public void LoadWeapon(Weapon weapon, Player player)
    {
        if (weapon == null || player == null)
            return;

        if (weapon.rightHand)
            TryLoad(weapon, rightHandSlot, player);
        else
            TryLoad(weapon, leftHandSlot, player);
        if (weapon.isMainWeapon)
        {
            player.UpdateAnimationGroup(weapon.weaponAnimGroup);
            currentWeapon = weapon;
        }
    }

    public void UnLoadWeapon(Weapon weapon, Player player)
    {
        if (weapon == null)
            return;
        if (weapon.rightHand)
            rightHandSlot.UnLoadWeapon();
        else
            leftHandSlot.UnLoadWeapon();
        player.UpdateAnimationGroup(player.DefaultGroup);
    }

    public void TryLoad(Weapon weapon, WeaponSlot slot, Player player)
    {
        if (slot.currentWeapon == weapon)
            UnLoadWeapon(weapon, player);
        else
        {
            if (slot.currentWeapon == null)
            {
                slot.LoadWeapon(weapon);
            }
            else
            {
                UnLoadWeapon(slot.currentWeapon, player);
                slot.LoadWeapon(weapon);
            }
        }
    }
    private WeaponSlot GetWeaponSlot(Weapon weapon)
    {
        if (!weapon.rightHand)
        {
            return leftHandSlot;
        }
        return rightHandSlot;
    }
    public void EnableWeaponCollider()
    {
        WeaponSlot slot = GetWeaponSlot(currentWeapon);
        slot.EnableCollider();
    }
    public void DisableCollider()
    {
        WeaponSlot slot = GetWeaponSlot(currentWeapon);
        slot.DisableCollider();
    }
}


