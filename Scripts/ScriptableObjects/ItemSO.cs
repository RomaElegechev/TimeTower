using UnityEngine;

[System.Serializable]
public class Item
{
    public string name;
    public TypeItem type;
    public Sprite sprite;
    public string description;
    public ItemRarity rarity;
    public float value;
    public int count;
    public int maxCount;
}

public enum ItemRarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

public enum TypeItem
{
    SpikeArmor,
    GreatArmor,
    DoubleDamage,
    BrakeProjectile,
    ProjectialeBreakProjectial,
    ChanceFreeUse,
    KillToDash,
    BreakToProjectiale,
    RegenHP,
    Damage,
    Speed,
    Health,
    Armor,
    UseToDamage,
    UseToHealth
}

[CreateAssetMenu()]
public class ItemSO : ScriptableObject
{
    public Item[] availableItems;
}
