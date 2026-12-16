using Unity.Android.Gradle;
using UnityEngine;

public class Entity_Stats :MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup;
    public Stat_ResourceGroup resources;
    public Stat_MajorGroup major;
    public Stat_OffensiveGroup offense;
    public Stat_DefenceGroup defense;
    protected virtual void Awake()
    {

    }
    public float GetElementalDamage( out DamageType damageType,float scaleFactor=1f)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();

        float bonusElementatalDamage=major.intelligence.GetValue();

        float highestDamage = fireDamage;
        damageType = DamageType.Fire;
        if(iceDamage>highestDamage)
        {
            highestDamage = iceDamage;
            damageType=DamageType.Ice;
        }
        if(lightningDamage>highestDamage)
        {
            highestDamage = lightningDamage;
            damageType=DamageType.Lightning;
        }

        if(highestDamage<=0)
        {
            damageType = DamageType.None;
            return 0;

        }

        float bonusFire = (damageType == DamageType.Fire) ? 0 : fireDamage * 0.5f;
        float bonusIce = (damageType == DamageType.Ice) ? 0 : iceDamage * 0.5f;
        float bonusLightning = (damageType == DamageType.Lightning) ? 0 : lightningDamage * 0.5f;

        float weakerElementsDamage=bonusFire+bonusIce+bonusLightning;
        float finalDamage = highestDamage + bonusElementatalDamage+weakerElementsDamage;
        return finalDamage*scaleFactor;
    }

    public float GetElementalResistance(DamageType damageType)
    {
        float baseResistance = 0;
        float bonusResistance = major.intelligence.GetValue() * .5f;
        switch (damageType)
        {
            case DamageType.Fire:
                baseResistance = defense.fireRes.GetValue();
                break;
            case DamageType.Ice:
                baseResistance= defense.iceRes.GetValue();
                break;
            case DamageType.Lightning:
                baseResistance=defense.lightningRes.GetValue();
                break;
        }
        float resistance = baseResistance + bonusResistance;
        float resistanceCup = 75f;
        float finalResistance = Mathf.Clamp(resistance, 0, resistanceCup)/100;
        return finalResistance;
    }
    public float GetPhysicalDamage(out bool isCrit,float scaleFactor=1f)
    {
        float baseDamage = GetBaseDamage();
        float totalCritChance=GetCritChance();
        float critPower = GetCritPower()/100;

         isCrit=Random.Range(0,100)<totalCritChance;
        float finalDamage=isCrit?baseDamage*critPower:baseDamage;
        return finalDamage*scaleFactor;
    }
    public float GetMaxHealth()
    {
        float health = resources.maxHealth.GetValue();
        float bonusHp = major.vitality.GetValue() * 7;
        float finalMaxHealth = health + bonusHp;
        return finalMaxHealth;
    } 

    public float GetEvasion()
    {
        float baseEvasion=defense.evasion.GetValue();
        float bonumEvasion=major.agility.GetValue() * 0.5f;
        float totalEvasion = baseEvasion + bonumEvasion;
        float evasionCap = 85;
        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap);   //把闪避限制在0-85   
        return finalEvasion;
    }
    public float GetBaseDamage()=>offense.damage.GetValue()+major.strength.GetValue();
    public float GetCritChance()=>offense.critChance.GetValue()+(major.agility.GetValue()*.3f);
    public float GetCritPower()=>   offense.critPower.GetValue()+(major.strength.GetValue()*.5f);
    public float GetBaseArmor()=> defense.armor.GetValue()+major.vitality.GetValue();
    public float GetArmorMitigation(float armorReducction)
    {
        float totalArmor=GetBaseArmor();

        float reductionMultiplier = Mathf.Clamp(1 - armorReducction, 0, 100);
        float effectiveArmor = totalArmor * reductionMultiplier;
        float mitigation = effectiveArmor / (effectiveArmor + 100);
        float mitigationCap = .85f;
        float finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);
        return finalMitigation;
     }
    public float GetArmorReduction()
    {
        float finalReduction=offense.armorReduction.GetValue()/100;
        return finalReduction;
    }
    public Stat GetStatByType(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHealth: return resources.maxHealth;
            case StatType.HealthRegen: return resources.healthRegen;

            case StatType.Strength: return major.strength;
            case StatType.Agility: return major.agility;
            case StatType.Intelligence: return major.intelligence;
            case StatType.Vitality: return major.vitality;

            case StatType.AttackSpeed: return offense.attackSpeed;
            case StatType.Damage: return offense.damage;
            case StatType.CritChance: return offense.critChance;
            case StatType.CritPower: return offense.critPower;
            case StatType.ArmorReduction: return offense.armorReduction;

            case StatType.FireDamage: return offense.fireDamage;
            case StatType.IceDamage: return offense.iceDamage;
            case StatType.LightningDamage: return offense.lightningDamage;

            case StatType.Armor: return defense.armor;
            case StatType.Evasion: return defense.evasion;

            case StatType.IceResistance: return defense.iceRes;
            case StatType.FireResistance: return defense.fireRes;
            case StatType.LightningResistance: return defense.lightningRes;

            default:
                Debug.LogWarning($"StatType {type} not implemented yet.");
                return null;
        }
    }
    [ContextMenu("Update Default Stat Setup")]
    public void ApplyDefaultStatSetup()
    {
        if (defaultStatSetup == null)
        {
            Debug.Log("No default stat setup assigned");
            return;
        }
        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critChance.SetBaseValue(defaultStatSetup.critChance);
        offense.critPower.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.iceRes.SetBaseValue(defaultStatSetup.iceResistance);
        defense.fireRes.SetBaseValue(defaultStatSetup.fireResistance);
        defense.lightningRes.SetBaseValue(defaultStatSetup.lightningResistance);

    }
}
