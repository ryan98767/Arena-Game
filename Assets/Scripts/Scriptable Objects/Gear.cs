using UnityEngine;
using System.Collections.Generic;

public enum EquipmentType
{
    Head,
    Body,
    Weapon,
    Accessory
}

[CreateAssetMenu(fileName = "EquipableItem", menuName = "ScriptableObjects/EquipableItem", order = 1)]
public class Gear : ScriptableObject
{
    public string gearName;

    public Sprite icon;
    public EquipmentType type;
    public EquipmentSet set;

    
    [Header("Stats")]
    public List<StatModifier> modifiers = new();
    

    [Header("Price")]
    public int price;
}






