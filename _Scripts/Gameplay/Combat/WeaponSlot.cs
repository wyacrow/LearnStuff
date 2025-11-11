using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSlot : MonoBehaviour
{
    public bool isRightHand;
    [SerializeField]
    private Transform slotPos;
    public Weapon currentWeapon{ get; private set; }
    private GameObject prefab;
    public void LoadWeapon(Weapon loadWeapon)
    {
        if (loadWeapon == null || currentWeapon == loadWeapon)
            return;
        currentWeapon = loadWeapon;
        prefab = Instantiate(loadWeapon.weaponPrefab, slotPos);
        // 装备行为的相关操作
    }
    public void UnLoadWeapon()
    {
        currentWeapon = null;
        if (prefab != null)
        {
            Destroy(prefab);
            prefab = null;
        }
    }

    public void EnableCollider()
    {
        if (prefab != null)
        {
            Collider collider = prefab.GetComponent<Collider>();
            if (collider != null)
            {
                Debug.Log("" + collider.gameObject.name);
                collider.isTrigger = true;
                collider.enabled = true;
            }
            else
            {
                Debug.LogError("没有碰撞器");
            }
        }
    }

    public void DisableCollider()
    {
        if (prefab != null)
        {
            Collider collider = prefab.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
                collider.isTrigger = false;
            }
            else
            {
                Debug.LogError("没有碰撞器");
            }
        }
    }

}
