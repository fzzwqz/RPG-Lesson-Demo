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
            sb.AppendLine("Used for crafting");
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
            sb.AppendLine("Unique effect:");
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
            case StatType.MaxHealth: return "Max Health";
            case StatType.HealthRegen: return "Health Regeneration";
            case StatType.Strength: return "Strength";
            case StatType.Agility: return "Agility";
            case StatType.Intelligence: return "Intelligence";
            case StatType.Vitality: return "Vitality";
            case StatType.AttackSpeed: return "Attack Speed";
            case StatType.Damage: return "Damage";
            case StatType.CritChance: return "Critical Chance";
            case StatType.CritPower: return "Critical Power";
            case StatType.ArmorReduction: return "Armor Reduction";
            case StatType.FireDamage: return "Fire Damage";
            case StatType.IceDamage: return "Ice Damage";
            case StatType.LightningDamage: return "Lightning Damage";
            case StatType.Armor: return "Armor";
            case StatType.Evasion: return "Evasion";
            case StatType.IceResistance: return "Ice Resistance";
            case StatType.FireResistance: return "Fire Resistance";
            case StatType.LightningResistance: return "Lightning Resistance";
            default: return "Unknown Stat";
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
