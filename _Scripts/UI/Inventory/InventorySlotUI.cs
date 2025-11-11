using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image icon;
    public TextMeshProUGUI amountText;
    public Button button;
    
    [Header("Data")]
    private int slotIndex;
    private InventorySlot slot;
    
    void Start()
    {
        //button.onClick.AddListener(OnButtonClick);
    }
    
    public void SetItem(InventorySlot slot)
    {
        this.slot = slot;
        
        if (slot.IsEmpty)
        {
            icon.gameObject.SetActive(false);
            amountText.gameObject.SetActive(false);
        }
        else
        {
            icon.gameObject.SetActive(true);
            icon.sprite = slot.item.icon;
            
            if (slot.item.maxStack > 1)
            {
                amountText.gameObject.SetActive(true);
                amountText.text = slot.amount.ToString();
            }
            else
            {
                amountText.gameObject.SetActive(false);
            }
        }
    }
    
    public void SetIndex(int index)
    {
        slotIndex = index;
    }
    
    void OnButtonClick()
    {
        if (!slot.IsEmpty)
        {
            InventoryManager.Instance.UseItem(slotIndex);
        }
    }
}