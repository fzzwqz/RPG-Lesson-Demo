using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class GameData 
{
    public int gold;
    public List<Inventory_Item> itemList;
    public SerializableDictionary<string, int> inventory;   //id-stacksize
    public SerializableDictionary<string, int> storageItems;
    public SerializableDictionary<string, int> storageMaterials;

    public SerializableDictionary<string, ItemType> equipItems;//slotType->itemSaveId;

    public int skillPoints;
    public SerializableDictionary<string, bool> skillTreeUI;
    public SerializableDictionary<SkillType, SkillUpgradeType> skillUpgrades;

    public SerializableDictionary<string, bool> unlockedCheckpoints;

    public string lastScenePlayed;
    public Vector3 lastPlayerPos;
    public GameData()
    {
        inventory=new SerializableDictionary<string, int>();
        storageItems=new SerializableDictionary<string, int>();
        storageMaterials=new SerializableDictionary<string, int>();

        equipItems = new SerializableDictionary<string, ItemType>();

        skillTreeUI = new SerializableDictionary<string, bool>();
        skillUpgrades = new SerializableDictionary<SkillType, SkillUpgradeType>();

        unlockedCheckpoints=new SerializableDictionary<string, bool>();
    }
}
