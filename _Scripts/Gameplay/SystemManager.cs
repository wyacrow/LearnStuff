using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemManager : Singleton<SystemManager>
{
    public WeaponManager weaponManager;
    public Player player;
    public Weapon testWeapon;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            weaponManager.LoadWeapon(testWeapon, player);
        }
    }
}
