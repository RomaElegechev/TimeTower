using System;
using UnityEngine;

[Serializable]
public class UpgradeDependency
{
    public UpgradeSO requiredUpgrade;
    public int requiredLevel = 1;
}

public enum UpgradeType
{
    HP,
    RegenHP,
    AttackSpeed,
    MoveSpeed,
    DashSpeed,
    DashDamage,
    DashTime,
    FramesInvicible,
    DashCooldown,
    Damage,
    AltAttackDamage,
    AltAttackCooldown,
    ChargeProjectial,
    ChargeDash,
    DodgeChance,
    Vampirizm,
    VampirizmHeal,
    VampirizmCooldown,
    TimeCharge,
    CostCharge
}

[CreateAssetMenu()]
public class UpgradeSO : ScriptableObject
{
    public string upgradeName;
    public Sprite icon;

    public UpgradeType upgradeType;
    public float value;

    public int minLevelForUpgarde;
    public int maxLevel;
    public int level;
    public string description;

    public UpgradeDependency[] dependencies;

    public bool IsAvaibalbe()
    {
        foreach (var dependency in dependencies)
        {
            if (dependency == null || dependency.requiredUpgrade == null)
            {
                continue;
            }

            if (dependency.requiredUpgrade.level < dependency.requiredLevel)
            {
                return false;
            }
        }

        return true;
    }

    public bool CanLevelUp() => maxLevel == 0 || level < maxLevel;
}