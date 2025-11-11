using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon/Base Weapon")]
public class Weapon : ScriptableObject
{
    public string weaponName;
    public Sprite weaponIcon;
    public AnimationGroup weaponAnimGroup;
    public bool rightHand;
    public GameObject weaponPrefab;
    [Tooltip("是否控制动作模组")]
    public bool isMainWeapon;
    // stats...
}