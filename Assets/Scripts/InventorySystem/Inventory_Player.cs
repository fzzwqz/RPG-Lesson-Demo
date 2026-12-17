using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Player : Inventory_Base
{
    public event Action<int> OnQuickSlotUsed;
    public List<Inventory_EquipmentSlot> equipList;
    public Inventory_Storage storage;
    [Header("Quick Item Slots")]
    public Inventory_Item[] quickItems = new Inventory_Item[2];

    [Header("Gold Info")]
    public int gold = 10000;

    protected override void Awake()
    {
        base.Awake();

        storage = FindFirstObjectByType<Inventory_Storage>();
    }
    public void TryEquipItem(Inventory_Item item)
    {
        var inventoryItem = FindItem(item);
        var matchingSlots = equipList.FindAll(slot => slot.slotType == item.itemData.ItemType);

        foreach (var slot in matchingSlots)
        {
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot); //匹配的格子
                return;
            }
        }           //找空槽的函数
        var slotToReplace = matchingSlots[0];
        var itemToUnequip = slotToReplace.equipedItem;
        UnequipItem(itemToUnequip, slotToReplace != null);
        EquipItem(inventoryItem, slotToReplace);
    }
    public void SetQuickItemInSlot(int slotNumber, Inventory_Item itemToSet)
    {
        quickItems[slotNumber - 1] = itemToSet;
        TriggerUpdateUI();
    }
    public void TryUseQuickItemInSlot(int passedSlotNumber)
    {
        int slotNumber = passedSlotNumber - 1;
        var itemToUse = quickItems[slotNumber];
        if (itemToUse == null) return;
        TryUseItem(itemToUse);
        if (FindItem(itemToUse) == null)
        {
            quickItems[slotNumber] = FindSameItem(itemToUse);
        }
        TriggerUpdateUI();
        OnQuickSlotUsed?.Invoke(slotNumber);
    }
    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        float savedHealthPercent = player.health.GetHealthPercent();
        slot.equipedItem = itemToEquip;
        slot.equipedItem.AddModifiers(player.stats);
        slot.equipedItem.AddItemEffect(player);

        player.health.SetHealthToPercent(savedHealthPercent);
        RemoveOneItem(itemToEquip);
    }
    public void UnequipItem(Inventory_Item itemToUnequip, bool replacingItem = false)
    {
        if (CanAddItem(itemToUnequip) == false && replacingItem == false)
        {
            Debug.Log("没有空间");
            return;
        }
        float savedHealthPercent = player.health.GetHealthPercent();
        var slotToUnequip = equipList.Find(slot => slot.equipedItem == itemToUnequip);
        if (slotToUnequip != null) slotToUnequip.equipedItem = null;
        itemToUnequip.RemoveModifiers(player.stats);
        itemToUnequip.RemoveItemEffect();

        AddItem(itemToUnequip);
        player.health.SetHealthToPercent(savedHealthPercent);
    }
    public override void SaveData(ref GameData data)
    {
        data.gold = gold;
        data.inventory.Clear();
        data.equipItems.Clear();
        foreach (var item in itemList)
        {
            if (item != null && item.itemData != null)
            {
                string saveId = item.itemData.saveID;

                if (data.inventory.ContainsKey(saveId) == false)
                    data.inventory[saveId] = 0;
                data.inventory[saveId] += item.stackSize;
            }
        }

        foreach(var slot in equipList)
        {
            if (slot.HasItem())
                data.equipItems[slot.equipedItem.itemData.saveID] = slot.slotType;
        }
    }
    public override void LoadData(GameData data)
    {
        gold = data.gold;
        foreach (var item in data.inventory)
        {
            string saveId = item.Key;
            int stackSize = item.Value;

            ItemDataSO itemData = itemDataBase.GetItemData(saveId);
            if (itemData == null)
            {
                Debug.LogWarning("没找到物品");
                continue;
            }
            for (int i = 0; i < stackSize; i++)
            {
                Inventory_Item itemToLoad = new Inventory_Item(itemData);
                AddItem(itemToLoad);
            }
        }
        foreach(var entry in data.equipItems)
        {
          string saveId=entry.Key;
            ItemType loadedSlotType = entry.Value;
            ItemDataSO itemData=itemDataBase.GetItemData(saveId);
            Inventory_Item itemToLoad=new Inventory_Item(itemData);
            var slot = equipList.Find(slot => slot.slotType == loadedSlotType && slot.HasItem() == false);

            slot.equipedItem = itemToLoad;
            slot.equipedItem.AddModifiers(player.stats);
            slot.equipedItem.AddItemEffect(player);
        }
        TriggerUpdateUI();
    }
}
