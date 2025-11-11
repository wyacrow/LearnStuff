using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInventory : UIPanel
{
    [Header("UI References")]
    public Transform itemsParent;
    public GameObject inventoryUI;

    [Header("Item Slot")]
    public GameObject slotPrefab;
    public TextMeshProUGUI stateText;
    public Image ShowImage;
    
    InventoryManager inventory;
    InventorySlotUI[] slots;
    public Action<InventorySlotUI> OnSlotSelected;
    
    void Start()
    {
        inventory = InventoryManager.Instance;
        inventory.onItemChangedCallback += UpdateUI;
        
        // 创建槽位UI
        slots = new InventorySlotUI[inventory.slots.Count];
        for (int i = 0; i < inventory.slots.Count; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, itemsParent);
            slots[i] = slotGO.GetComponent<InventorySlotUI>();
            int index = i; // 创建局部副本以避免闭包问题
            slots[i].SetIndex(index);
        }
        
        UpdateUI();
    }
    
    void Update()
    {
        // 按I键切换背包显示/隐藏
        if (Input.GetKeyDown(KeyCode.I))
        {
            inventoryUI.SetActive(!inventoryUI.activeSelf);
        }
    }

    void UpdateUI()
    {
        for (int i = 0; i < inventory.slots.Count; i++)
        {
            if (i < slots.Length)
            {
                slots[i].SetItem(inventory.slots[i]);
            }
        }
    }
}