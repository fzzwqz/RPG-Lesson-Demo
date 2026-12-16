using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_ItemSlot : MonoBehaviour,IPointerDownHandler,IPointerEnterHandler,IPointerExitHandler
{
    public Inventory_Item itemInSlot {  get; private set; } //物品信息
    protected Inventory_Player inventory;
    protected UI ui;
    protected RectTransform rect;
    [Header("UI Slot  Setup")]
    [SerializeField] protected Image itemIcon;    //物品图案
    [SerializeField] protected TextMeshProUGUI itemStackSize;
    protected virtual void Awake()
    {
        ui= GetComponentInParent<UI>();
        rect = GetComponent<RectTransform>();
        inventory = FindAnyObjectByType<Inventory_Player>();
    }
    public void UpdateSlot(Inventory_Item item)
    {
        itemInSlot = item;
        if(itemInSlot==null)
        {
            itemStackSize.text = "";
            itemIcon.color = Color.clear;
            return;
        }
        Color color= Color.white; color.a = .9f;
        itemIcon.color= color;
        itemIcon.sprite=itemInSlot.itemData.itemIcon;
        itemStackSize.text =item.stackSize>1? item.stackSize.ToString():"";
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null||itemInSlot.itemData.ItemType==ItemType.Material) return;

        bool alternativeInput = Input.GetKey(KeyCode.LeftControl);

        if (alternativeInput) 
        {
            inventory.RemoveOneItem(itemInSlot);
        }
        else
        {
            if (itemInSlot.itemData.ItemType == ItemType.Consumable)
            {
                inventory.TryUseItem(itemInSlot);
            }
            else
                inventory.TryEquipItem(itemInSlot);
        }
        if (itemInSlot == null)
            ui.itemToolTip.ShowToolTip(false, null);
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        
        if(itemInSlot==null) return;
        ui.itemToolTip.ShowToolTip(true, rect, itemInSlot);

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.itemToolTip.ShowToolTip(false, null);
    
    }
}
