using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public Item item;
    public int amount;

    public InventorySlot(Item item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }

    public bool IsEmpty => item == null;
    
    public bool CanAddItem(Item newItem, int count = 1)
    {
        if (item == null) return true;
        if (item != newItem) return false;
        if (item.maxStack <= 1) return false;
        return amount + count <= item.maxStack;
    }
    
    public bool AddItem(Item newItem, int count = 1)
    {
        if (!CanAddItem(newItem, count)) return false;
        
        if (item == null)
        {
            item = newItem;
            amount = count;
        }
        else
        {
            amount += count;
        }
        return true;
    }
    
    public bool RemoveItem(int count = 1)
    {
        if (item == null) return false;
        
        amount -= count;
        if (amount <= 0)
        {
            item = null;
            amount = 0;
        }
        return true;
    }
}