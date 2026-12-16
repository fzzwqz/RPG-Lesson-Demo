using UnityEngine;

public class UI_Craft : MonoBehaviour
{
    [SerializeField] private UI_ItemSlotParent inventoryParent;
    private Inventory_Player inventory;
    private UI_CraftSlot[] craftSlots;      //每个按钮下的栏,应该是为了后面点按钮时可以传递目标材料信息给右栏,目前是一个按钮对应的Button
    private UI_CraftListButton[] craftListButtons;

    private UI_CraftPreview craftPreviewUI;

    private void Awake()
    {
    }
    public void SetupCraftUI(Inventory_Storage storage)
    {
        inventory=storage.playerInventory;
        inventory.OnInventoryChange += UpdateUI;
        UpdateUI();
        craftPreviewUI = GetComponentInChildren<UI_CraftPreview>(true);
        craftPreviewUI.SetupCraftPreview(storage);
        SetupCraftListButtons();
    }
    private void SetupCraftListButtons()
    {
        craftSlots=GetComponentsInChildren<UI_CraftSlot>(true);
        craftListButtons = GetComponentsInChildren<UI_CraftListButton>(true);
        foreach(var slot in craftSlots)
                slot.gameObject.SetActive(false);
        foreach(var button in craftListButtons)
        {
            button.SetCraftSlots(craftSlots);
        }
    }
    private void UpdateUI() => inventoryParent.UpdateSlots(inventory.itemList);
}
