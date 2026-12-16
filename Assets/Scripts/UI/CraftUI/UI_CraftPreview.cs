using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftPreview : MonoBehaviour
{
    private Inventory_Item itemToCraft;
    private Inventory_Storage storage;
    private UI_CraftPreviewSlot[] craftPreviewSlots;

    [Header("Item Preview Setup")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemInfo;
    [SerializeField] private TextMeshProUGUI buttonText;

    public void ConfirmCraft()
    {
        if (itemToCraft == null)
        {
            buttonText.text = "选择一个物品";
            return;
        }
        if (storage.CanCraftItem(itemToCraft))
        {
            storage.CraftItem(itemToCraft);
        }
        UpdateCraftPreviewSlots();
    }

    public void SetupCraftPreview(Inventory_Storage storage)
    {
        this.storage = storage;
        craftPreviewSlots = GetComponentsInChildren<UI_CraftPreviewSlot>();
        foreach(var slot in craftPreviewSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }
    public void UpdateCraftPreview(ItemDataSO itemData)
    {
        itemToCraft = new Inventory_Item(itemData);
        itemName.text = itemData.name;
        itemIcon.sprite = itemData.itemIcon;
        itemInfo.text = itemToCraft.GetItemInfo();
        UpdateCraftPreviewSlots();
    }

    private void UpdateCraftPreviewSlots()
    {
        foreach (var slot in craftPreviewSlots)
        {
            slot.gameObject.SetActive(false);
        }
        for (int i = 0; i < itemToCraft.itemData.craftRecipe.Length; i++)
        {
            Inventory_Item requiredItem = itemToCraft.itemData.craftRecipe[i];
            int avaliableAmount = storage.GetAvaliableAmountOf(requiredItem.itemData);
            craftPreviewSlots[i].gameObject.SetActive(true);
            craftPreviewSlots[i].SetupMaterialSlot(requiredItem.itemData, avaliableAmount, requiredItem.stackSize);
        }
    }
}
