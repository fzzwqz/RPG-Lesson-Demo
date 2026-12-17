using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    private  Inventory_Player inventory;
    [SerializeField] private UI_ItemSlotParent inventorySlotsParent;
    [SerializeField] private UI_EquipSlotParent uiEquipSlotParent;
    [SerializeField] private TextMeshProUGUI goldText;
    private void Awake()
    {
        inventory = FindFirstObjectByType<Inventory_Player>();            //player上的Inventory

        inventory.OnInventoryChange += UpdateUI;    //绑定事件
        UpdateUI();                                                            
    }
    private void OnEnable()
    {
        if (inventory == null) return;
        UpdateUI();
    }
    private void UpdateUI()
    {
        inventorySlotsParent.UpdateSlots(inventory.itemList);
        uiEquipSlotParent.UpdataEquipmentSlots(inventory.equipList);
        goldText.text = inventory.gold.ToString("N0") + "金";
    }

}
