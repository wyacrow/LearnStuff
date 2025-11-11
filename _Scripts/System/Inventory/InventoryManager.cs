using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    [Header("Inventory Settings")]
    public int inventorySize = 20;
    
    [Header("Inventory Data")]
    public List<InventorySlot> slots = new List<InventorySlot>();
    
    // 定义事件
    public delegate void OnItemChanged();
    public OnItemChanged onItemChangedCallback;
    
    protected override void Awake()
    {
        base.Awake();
        
        // 初始化背包槽位
        for (int i = 0; i < inventorySize; i++)
        {
            slots.Add(new InventorySlot(null, 0));
        }
    }
    
    /// <summary>
    /// 添加物品到背包
    /// </summary>
    /// <param name="item">要添加的物品</param>
    /// <param name="amount">添加的数量</param>
    /// <returns>是否添加成功</returns>
    public bool AddItem(Item item, int amount = 1)
    {
        if (item == null) return false;
        
        // 检查是否有可以堆叠的槽位
        if (item.maxStack > 1)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].CanAddItem(item, amount))
                {
                    slots[i].AddItem(item, amount);
                    onItemChangedCallback?.Invoke();
                    return true;
                }
            }
        }
        
        // 寻找空槽位
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].IsEmpty)
            {
                slots[i] = new InventorySlot(item, amount);
                onItemChangedCallback?.Invoke();
                return true;
            }
        }
        
        Debug.Log("背包已满，无法添加物品: " + item.name);
        return false;
    }
    
    /// <summary>
    /// 从背包中移除物品
    /// </summary>
    /// <param name="item">要移除的物品</param>
    /// <param name="amount">移除的数量</param>
    /// <returns>是否移除成功</returns>
    public bool RemoveItem(Item item, int amount = 1)
    {
        if (item == null) return false;
        
        // 查找包含该物品的槽位
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
            {
                if (slots[i].amount >= amount)
                {
                    slots[i].RemoveItem(amount);
                    onItemChangedCallback?.Invoke();
                    return true;
                }
                else
                {
                    amount -= slots[i].amount;
                    slots[i].RemoveItem(slots[i].amount);
                }
            }
        }
        
        return amount <= 0;
    }
    
    /// <summary>
    /// 检查背包中是否有足够的物品
    /// </summary>
    /// <param name="item">要检查的物品</param>
    /// <param name="amount">需要的数量</param>
    /// <returns>是否有足够物品</returns>
    public bool HasItem(Item item, int amount = 1)
    {
        if (item == null) return false;
        
        int totalCount = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
            {
                totalCount += slots[i].amount;
                if (totalCount >= amount) return true;
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// 获取物品总数
    /// </summary>
    /// <param name="item">要查询的物品</param>
    /// <returns>物品总数</returns>
    public int GetItemCount(Item item)
    {
        if (item == null) return 0;
        
        int totalCount = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].item == item)
            {
                totalCount += slots[i].amount;
            }
        }
        
        return totalCount;
    }
    
    /// <summary>
    /// 使用物品
    /// </summary>
    /// <param name="slotIndex">槽位索引</param>
    public void UseItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;
        
        InventorySlot slot = slots[slotIndex];
        if (slot.IsEmpty) return;
        
        slot.item.Use();
        
        // 如果是可消耗物品且maxStack为1，则减少数量
        if (slot.item.itemType == Item.ItemType.Consumable)
        {
            slot.RemoveItem(1);
            onItemChangedCallback?.Invoke();
        }
    }
    
    /// <summary>
    /// 清空背包
    /// </summary>
    public void ClearInventory()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i] = new InventorySlot(null, 0);
        }
        onItemChangedCallback?.Invoke();
    }
}