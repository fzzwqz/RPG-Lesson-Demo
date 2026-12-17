using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    [SerializeField] private TextMeshProUGUI itemPrice;
    [SerializeField] private Transform merchantInfo;
    [SerializeField] private Transform inventoryInfo;
    public  void ShowToolTip(bool show, RectTransform targetRect,Inventory_Item itemToShow,bool buyPrice=false,bool showMerchantInfo=false)
    {
        base.ShowToolTip(show, targetRect);
        merchantInfo.gameObject.SetActive(showMerchantInfo);
        inventoryInfo.gameObject.SetActive(!showMerchantInfo);
        int price=buyPrice?itemToShow.buyPrice:Mathf.FloorToInt(itemToShow.sellPrice);
        int totalPrice = price * itemToShow.stackSize;

        string fullStackPrice = ($"价格：{price}×{itemToShow.stackSize}-{totalPrice}金");
        string singleStackPrice = ($"价格：{price}金");

        itemPrice.text = itemToShow.stackSize > 1 ? fullStackPrice : singleStackPrice;
        itemType.text = GetItemTypeName(itemToShow.itemData.ItemType);
        itemInfo.text = itemToShow.GetItemInfo();

        string color = GetColorByRarity(itemToShow.itemData.itemRarity);
        itemName.text = GetColoredText(color, itemToShow.itemData.itemName);
    }
    private string GetItemTypeName(ItemType type)
    {
        switch (type)
        {
            case ItemType.Material: return "材料";
            case ItemType.Weapon: return "武器";
            case ItemType.Armor: return "护甲";
            case ItemType.Trinket: return "饰品";
            case ItemType.Consumable: return "消耗品";
            default: return type.ToString();
        }
    }
    private string GetColorByRarity(int rarity)
    {
        if (rarity <= 100) return "white";
        if (rarity <= 300) return "green";
        if (rarity <= 600) return "blue";
        if (rarity <= 850) return "purple";
        return "orange";
    }
}
