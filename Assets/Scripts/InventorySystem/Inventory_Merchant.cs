using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Material item", fileName = "Material data -")]
public class Inventory_Merchant : Inventory_Base
{
    private Inventory_Player inventory;

    [SerializeField] private ItemListDataSO shopData;
    [SerializeField] private int minItemsAmount = 4;

    protected override void Awake()
    {
        base.Awake();
        FillShopList();
    }

    public void TryBuyItem(Inventory_Item itemToBuy,bool buyFullStack)
    {
        int amountToBuy=buyFullStack ? itemToBuy.stackSize : 1;
        for(int i=0;i<amountToBuy;i++)
        {
            if (inventory.gold < itemToBuy.buyPrice)
            {
                Debug.Log("钱不够");
                return;
            }
            if(itemToBuy.itemData.ItemType==ItemType.Material)
            {
                inventory.storage.AddMaterialToStash(itemToBuy);
            }
            else
            {
                if(inventory.CanAddItem(itemToBuy))
                {
                    var itemToAdd = new Inventory_Item(itemToBuy.itemData);
                    inventory.AddItem(itemToAdd);
                }
            }
            inventory.gold -= itemToBuy.buyPrice;
            RemoveOneItem(itemToBuy);
        }
        TriggerUpdateUI();
    }
    public void TrySellItem(Inventory_Item itemToSell,bool sellFullStack)
    {
        int amountToSell=sellFullStack?itemToSell.stackSize:1;
        for(int i = 0; i < amountToSell; i++)
        {
            int sellPrice = Mathf.FloorToInt(itemToSell.sellPrice);
            inventory.gold += sellPrice;
            inventory.RemoveOneItem(itemToSell);   
        }
        TriggerUpdateUI();
    }
    public void FillShopList()
    {
        itemList.Clear();
        List<Inventory_Item> possibleItems=new List<Inventory_Item> ();
        foreach(var itemData in shopData.itemList)
        {
            int randomStack=Random.Range (itemData.minStackSizeAtShop,itemData.maxStackSizeAtShop+1);
            int finalStack = Mathf.Clamp(randomStack, 1, itemData.maxStackSize);//对于一个物品，以最大堆叠为前提，进行随机
            Inventory_Item itemToAdd = new Inventory_Item(itemData);
            itemToAdd.stackSize=finalStack;
            possibleItems.Add(itemToAdd);
        }
        int randomItemAmount = Random.Range(minItemsAmount, maxInventorySize + 1);//随机售卖的种类
        int finalAmount = Mathf.Clamp(randomItemAmount, 1, possibleItems.Count);        //售卖的种类不超过自身拥有的数量

        for(int i=0;i<finalAmount;i++)
        {
            var index = Random.Range(0, possibleItems.Count);
            var item=possibleItems[index];
            if(CanAddItem(item))
            {
                possibleItems.Remove(item);
                AddItem(item);
            }
        }
        TriggerUpdateUI();
     }

    public void SetInventory(Inventory_Player inventory) =>this. inventory = inventory;
}
