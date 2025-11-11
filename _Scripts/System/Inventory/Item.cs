using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    new public string name = "New Item";
    public Sprite icon = null;
    public bool isDefaultItem = false;
    
    [TextArea(1, 3)]
    public string description = "Item description";
    
    public enum ItemType
    {
        Consumable,
        Equipment,
        Quest,
        Material
    }
    
    public ItemType itemType = ItemType.Material;
    public int maxStack = 1; // 最大堆叠数量，1表示不可堆叠

    public virtual void Use()
    {
        // 子类可以重写此方法来定义物品使用效果
        Debug.Log("Using " + name);
    }
}