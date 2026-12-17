using System;
using System.Text;
using UnityEngine;
[Serializable]
public class Inventory_Item 
{
    private string itemId;
    public ItemDataSO itemData;
    public int stackSize=1;
    public ItemModifier[] modifiers {  get; private set; }
    public ItemEffect_DataSO itemEffect;

    public int buyPrice {  get; private set; }  
    public float sellPrice {  get; private set; }
    //为什么要有Modifier:每个可拾取物可能是武器，也可能是收集品，对有属性加成的物品
    public Inventory_Item(ItemDataSO itemData)
    {
            this.itemData = itemData;
        modifiers=EquipmentData()?.modifiers;
        itemEffect = itemData.itemEffect;
        itemId = itemData.itemName +" - "+ Guid.NewGuid();
        buyPrice = itemData.itemPrice;
        sellPrice = itemData.itemPrice * .35f;
    }
    public void AddModifiers(Entity_Stats playerStats)
    {
        foreach(var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.AddModifier(mod.value,itemId);
        }
    }
    public void AddItemEffect(Player player)=>itemEffect?.Subscribe(player);
    public void RemoveItemEffect( )=>itemEffect?.Unsubscribe();
    public void RemoveModifiers(Entity_Stats playerStats)
    {
        foreach(var mod in modifiers)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            statToModify.RemoveModifier(itemId);
        }
    }
    private EquipmentDataSO EquipmentData()
    {
        if (itemData is EquipmentDataSO equipment)         
            //检查itemData是不是EuipmentDataSO类型的变量，是的话就赋给后面的变量
            return equipment;
        return null;
    }
    public bool CanAddStack() => stackSize < itemData.maxStackSize;
    public void AddStack()=> stackSize++;
    public void RemoveStack()=> stackSize--;
    public string GetItemInfo()
    {
        StringBuilder sb=new StringBuilder();
        if(itemData.ItemType==ItemType.Material)
        {
            sb.AppendLine("");
            sb.AppendLine("用于合成");
            sb.AppendLine("");
            sb.AppendLine("");
            return sb.ToString();
        }
        if (itemData.ItemType == ItemType.Consumable)
        {
            sb.AppendLine("");
            sb.AppendLine(itemEffect.effectDescription);
            sb.AppendLine("");
            sb.AppendLine("");
            return sb.ToString();
        }

        sb.AppendLine("");
        foreach (var mod in modifiers)
        {
            string modType = GetStatNameByType(mod.statType);
            string modValue = IsPercentageStat(mod.statType) ? mod.value.ToString() + "%" : mod.value.ToString();
            sb.AppendLine("+" + modValue + " " + modType);
        }
        if (itemEffect != null)
        {
            sb.AppendLine("");
            sb.AppendLine("独特效果：");
            sb.AppendLine(itemEffect.effectDescription);
        }
        sb.AppendLine("");
        sb.AppendLine("");
        return sb.ToString();
    }
    private string GetStatNameByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return "最大生命";
            case StatType.HealthRegen: return "生命再生";
            case StatType.Strength: return "力量";
            case StatType.Agility: return "敏捷";
            case StatType.Intelligence: return "智力";
            case StatType.Vitality: return "体力";
            case StatType.AttackSpeed: return "攻击速度";
            case StatType.Damage: return "伤害";
            case StatType.CritChance: return "暴击率";
            case StatType.CritPower: return "暴击伤害";
            case StatType.ArmorReduction: return "护甲穿透";
            case StatType.FireDamage: return "火焰伤害";
            case StatType.IceDamage: return "冰霜伤害";
            case StatType.LightningDamage: return "闪电伤害";
            case StatType.Armor: return "护甲";
            case StatType.Evasion: return "闪避";
            case StatType.IceResistance: return "冰霜抗性";
            case StatType.FireResistance: return "火焰抗性";
            case StatType.LightningResistance: return "闪电抗性";
            default: return "未知属性";
        }
    }
    private bool IsPercentageStat(StatType type)
    {
        switch (type)
        {
            case StatType.CritChance:
            case StatType.CritPower:
            case StatType.ArmorReduction:
            case StatType.IceResistance:
            case StatType.FireResistance:
            case StatType.LightningResistance:
            case StatType.AttackSpeed:
            case StatType.Evasion:
                return true;
            default:
                return false;
        }
    }
}
