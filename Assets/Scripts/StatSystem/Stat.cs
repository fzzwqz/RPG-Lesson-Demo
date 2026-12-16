using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;
[Serializable]
public class Stat
{
    [SerializeField]private float defaultValue;
    [SerializeField] private List<StatModifier> modifiers = new List<StatModifier>();
    private bool isModified = true;
    private float finalValue;
    public float GetValue()
    {
        if(isModified)
        {
            finalValue = GetFinalValue();
            isModified = false;
        }
        return finalValue;
    }
    public void AddModifier(float value,string source)
    {
        StatModifier modToAdd = new StatModifier(value, source);
        modifiers.Add(modToAdd);
        isModified = true;
    }
    public void RemoveModifier(string source) 
    {
        modifiers.RemoveAll(m => m.source == source);
        isModified = true;
    }

    private float GetFinalValue()
    {
        float finalValue= defaultValue;
        foreach(var modifier in modifiers)
        {
            finalValue = finalValue + modifier.value;
        }
        return finalValue;
    }
    public void SetBaseValue(float value)=>defaultValue = value;
}
[Serializable]
public class StatModifier
{
    public float value;
    public string source;
    public StatModifier(float value, string source)
    {
        this.value = value;
        this.source = source;
    }
}
