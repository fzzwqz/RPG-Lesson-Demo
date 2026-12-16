using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftSlot : MonoBehaviour
{//这是每个按钮下展开的每个节点
    private ItemDataSO itemToCraft;
    [SerializeField] private UI_CraftPreview craftPreview;      //预览窗口
    [SerializeField] private TextMeshProUGUI craftItemName;
    [SerializeField] private Image craftItemIcon;

    public void SetupButton(ItemDataSO craftData)
    {
        this.itemToCraft= craftData;

        this.craftItemName .text= craftData.itemName;
        this.craftItemIcon.sprite= craftData.itemIcon;
    }
    public void UpdateCraftPreview() => craftPreview.UpdateCraftPreview(itemToCraft);       //每次点击按钮后，通过自身信息更新preview面板
}
