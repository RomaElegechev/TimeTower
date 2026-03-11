using UnityEngine;
using System.Collections.Generic;
using System;

public class LevelUpSystem : MonoBehaviour
{
    public static LevelUpSystem instance {  get; private set; }

    [SerializeField] private GameObject _levelUpCanvas;

    [SerializeField] private UpgradeButton[] _upgradeButtons;

    [SerializeField] private UpgradeSO[] _allUpgrades;

    private List<UpgradeSO> _currentOptions = new List<UpgradeSO>();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _levelUpCanvas.SetActive(false);
        Player.Instance.OnPlayerLevelUp += Player_OnPlayerLevelUp;
        RestartLevels();
    }

    public void SelectUpgrade(UpgradeSO upgrade)
    {
        ApplyUpgrade(upgrade);

        EndUpgades();
    }

    private void ApplyUpgrade(UpgradeSO upgrade)
    {
        upgrade.level++;

        switch(upgrade.upgradeType)
        {
            case UpgradeType.HP:
                Player.Instance.HealthUpUpgrade(upgrade.value);
                break;
            case UpgradeType.RegenHP:
                Player.Instance.HealthRegenUpUpgrade(upgrade.value);
                break;
            case UpgradeType.MoveSpeed:
                Player.Instance.MoveSpeedUpUpgrade(upgrade.value);
                break;
            case UpgradeType.Damage:
                Player.Instance.DamageUpUpgrade(upgrade.value);
                break;
            case UpgradeType.DashSpeed:
                Player.Instance.DashSpeedUpgrade(upgrade.value);
                break;
            case UpgradeType.DashTime:
                Player.Instance.DashTimeUpgarade(upgrade.value);
                break;
            case UpgradeType.DashDamage:
                Player.Instance.DashDamageUpgrade(upgrade.value);
                break;
            case UpgradeType.DashCooldown:
                Player.Instance.DashCooldownUpgrade(upgrade.value);
                break;
            case UpgradeType.AttackSpeed:
                Player.Instance.AttackSpeedUpgrade(upgrade.value);
                break;
            case UpgradeType.FramesInvicible:
                Player.Instance.InvisibleTimeUpgrade(upgrade.value);
                break;
            case UpgradeType.AltAttackDamage:
                Player.Instance.SwordProjectileDamageUpgrade(upgrade.value);
                break;
            case UpgradeType.AltAttackCooldown:
                Player.Instance.SwordProjectileCooldownUpgrade(upgrade.value);
                break;
            case UpgradeType.ChargeProjectial:
                Player.Instance.ProjectialeChargeUpgrade((int)upgrade.value);
                break;
            case UpgradeType.ChargeDash:
                Player.Instance.DashChargeUpgrade((int)upgrade.value);
                break;
            case UpgradeType.DodgeChance:
                Player.Instance.DodgeChanceUpgrade((int)upgrade.value);
                break;
            case UpgradeType.Vampirizm:
                Player.Instance.VampirizmUpgrade();
                break;
            case UpgradeType.VampirizmCooldown:
                Player.Instance.VampirizmCooldownUpgrade((int)upgrade.value);
                break;
            case UpgradeType.VampirizmHeal:
                Player.Instance.VampirizmHealUpgrade(upgrade.value);
                break;
            case UpgradeType.TimeCharge:
                FloorManager.Instance.TimeChargeUpgrade(upgrade.value);
                break;
            case UpgradeType.CostCharge:
                FloorManager.Instance.CostChargeUpgrade(upgrade.value);
                break;
        }
    }

    private void Player_OnPlayerLevelUp(object sender, EventArgs e)
    {
        SoundManager.Instance.SetPauseState(true);
        Time.timeScale = 0f;

        ShowUpgrades();
    }

    private void EndUpgades()
    {
        _levelUpCanvas.SetActive(false);
        Time.timeScale = 1.0f;

        SoundManager.Instance.SetPauseState(false);
        Player.Instance.CheckLevelUp();
    }

    private void ShowUpgrades()
    {
        _levelUpCanvas.SetActive(true);
        GenerateRandomUpgrades();

        for(int i = 0; i < _upgradeButtons.Length; i++)
        {
            if (i < _currentOptions.Count)
            {
                _upgradeButtons[i].Setup(_currentOptions[i], SelectUpgrade);
            }
            else
            {
                _upgradeButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void GenerateRandomUpgrades()
    {
        _currentOptions.Clear();

        List<UpgradeSO> _availableUpgrades = new List<UpgradeSO>();
        foreach (UpgradeSO upgrade in _allUpgrades)
        {
            if (upgrade.CanLevelUp() && upgrade.IsAvaibalbe())
            {
                _availableUpgrades.Add(upgrade);
            }
        }

        for (int i = 0; i < 3 && _availableUpgrades.Count > 0; i++)
        {
            UpgradeSO selectedUpgrade = _availableUpgrades[UnityEngine.Random.Range(0, _availableUpgrades.Count - 1)];
            _currentOptions.Add(selectedUpgrade);
            _availableUpgrades.Remove(selectedUpgrade);
        }
    }

    private void RestartLevels()
    {
        for (int i = 0; i < _allUpgrades.Length;i++)
        {
            _allUpgrades[i].level = 0;
        }
    }
}

